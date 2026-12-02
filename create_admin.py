"""Create or update the single configured administrator account in SQL Server.

Set ADMIN_NAME, ADMIN_USERNAME, ADMIN_EMAIL, ADMIN_PHONE, and ADMIN_PASSWORD
in CRM_PROJECT/.env before running this script. Values are never printed.
"""

import os

from werkzeug.security import generate_password_hash

# Importing get_connection loads CRM_PROJECT/.env via python-dotenv.
from backend.database import get_connection


def main():
    name = os.getenv("ADMIN_NAME", "").strip()
    username = os.getenv("ADMIN_USERNAME", "").strip()
    email = os.getenv("ADMIN_EMAIL", "").strip()
    phone = os.getenv("ADMIN_PHONE", "").strip()
    password = os.getenv("ADMIN_PASSWORD", "")
    if not all((name, username, email, phone, password)):
        raise RuntimeError(
            "Set ADMIN_NAME, ADMIN_USERNAME, ADMIN_EMAIL, ADMIN_PHONE, and ADMIN_PASSWORD in CRM_PROJECT/.env."
        )
    if (len(name) > 100 or len(username) > 50 or len(email) > 100
            or len(phone) != 10 or not phone.isdigit()):
        raise RuntimeError("Administrator name, username, email, or phone does not fit the CRM_DB2 schema.")

    connection = get_connection()
    try:
        cursor = connection.cursor()
        try:
            cursor.execute("""
                SELECT ma_nhan_vien
                FROM dbo.nhan_vien WITH (UPDLOCK, HOLDLOCK)
                WHERE vai_tro = N'Quản trị viên'
            """)
            administrators = cursor.fetchall()
            if len(administrators) > 1:
                raise RuntimeError(
                    "CRM_DB2 already has multiple administrators; resolve them before initializing the fixed admin account."
                )

            administrator_id = administrators[0].ma_nhan_vien if administrators else None
            cursor.execute("""
                SELECT ma_nhan_vien
                FROM dbo.nhan_vien WITH (UPDLOCK, HOLDLOCK)
                WHERE ten_dang_nhap = ?
            """, (username,))
            username_account = cursor.fetchone()
            if (administrator_id is not None and username_account
                    and username_account.ma_nhan_vien != administrator_id):
                raise RuntimeError(
                    "ADMIN_USERNAME is already assigned to a different employee account."
                )

            cursor.execute("""
                SELECT 1 FROM dbo.khach_hang
                WHERE ten_dang_nhap = ? OR email = ?
            """, (username, email))
            if cursor.fetchone():
                raise RuntimeError(
                    "ADMIN_USERNAME or ADMIN_EMAIL is already assigned to a customer account."
                )
            if administrator_id is None and username_account:
                administrator_id = username_account.ma_nhan_vien

            password_hash = generate_password_hash(password)

            if administrator_id is not None:
                cursor.execute(
                    """
                    UPDATE dbo.nhan_vien
                    SET ten_dang_nhap = ?, ho_ten = ?, email = ?, so_dien_thoai = ?, mat_khau = ?,
                        vai_tro = N'Quản trị viên', dang_hoat_dong = 1
                    WHERE ma_nhan_vien = ?
                    """,
                    (username, name, email, phone, password_hash, administrator_id),
                )
                result = "Fixed administrator account updated successfully."
            else:
                cursor.execute(
                    """
                    INSERT INTO dbo.nhan_vien
                        (ten_dang_nhap, email, mat_khau, ho_ten, so_dien_thoai, vai_tro, ngay_tao)
                    VALUES (?, ?, ?, ?, ?, N'Quản trị viên', DATEADD(HOUR, 7, GETUTCDATE()))
                    """,
                    (username, email, password_hash, name, phone),
                )
                result = "Fixed administrator account created successfully."

            connection.commit()
            print(result)
        finally:
            cursor.close()
    finally:
        connection.close()


if __name__ == "__main__":
    try:
        main()
    except Exception as error:
        # Error text can include connection details, so avoid dumping credentials.
        print(f"Could not save administrator account: {type(error).__name__}: {error}")
        raise SystemExit(1)
