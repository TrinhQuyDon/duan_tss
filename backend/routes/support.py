import re
from datetime import date, datetime
from functools import wraps

import pyodbc
from flask import Blueprint, current_app, jsonify, request, session
from werkzeug.security import check_password_hash, generate_password_hash

from backend.database import get_connection

support_bp = Blueprint("support_api", __name__, url_prefix="/api/support")
CUSTOMER_ROLE = "Khách hàng"
EMPLOYEE_ROLE = "Nhân viên"
ADMIN_ROLE = "Quản trị viên"


def roles_required(*roles):
    def decorate(view):
        @wraps(view)
        def wrapped(*args, **kwargs):
            if not session.get("vai_tro"):
                return jsonify(message="Vui lòng đăng nhập."), 401
            if session["vai_tro"] not in roles:
                return jsonify(message="Bạn không có quyền truy cập chức năng này."), 403
            return view(*args, **kwargs)
        return wrapped
    return decorate


admin_required = roles_required(ADMIN_ROLE)
staff_required = roles_required(ADMIN_ROLE, EMPLOYEE_ROLE)


def close_db(cursor, connection):
    if cursor:
        cursor.close()
    if connection:
        connection.close()


def format_date(value):
    if isinstance(value, (datetime, date)):
        return value.isoformat()
    return str(value or "")


def valid_phone(value):
    return bool(re.fullmatch(r"[0-9]{10}", value))


def password_matches(stored_password, password):
    if not stored_password:
        return False
    try:
        return check_password_hash(stored_password, password)
    except (TypeError, ValueError):
        return False


@support_bp.get("/settings")
def public_settings():
    return jsonify(supportEmail=current_app.config.get("SUPPORT_EMAIL", ""))


@support_bp.post("/login")
def login():
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu đăng nhập không hợp lệ."), 400
    username = str(data.get("username", "")).strip()
    password = str(data.get("password", ""))
    if not username or not password:
        return jsonify(message="Nhập tên đăng nhập và mật khẩu."), 400
    if not current_app.secret_key:
        return jsonify(message="Thiếu SECRET_KEY trong CRM_PROJECT/.env."), 503

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT ma_khach_hang AS account_id, ho_ten AS full_name,
                   ten_dang_nhap, mat_khau, N'Khách hàng' AS vai_tro,
                   email, so_dien_thoai, CAST(NULL AS bit) AS dang_hoat_dong
            FROM dbo.khach_hang
            WHERE ten_dang_nhap = ?
            UNION ALL
            SELECT ma_nhan_vien, ho_ten, ten_dang_nhap, mat_khau, vai_tro,
                   email, so_dien_thoai, dang_hoat_dong
            FROM dbo.nhan_vien
            WHERE ten_dang_nhap = ?
        """, (username, username))
        accounts = cursor.fetchall()
        if (len(accounts) != 1
                or (accounts[0].dang_hoat_dong is not None
                    and not accounts[0].dang_hoat_dong)
                or not password_matches(accounts[0].mat_khau, password)):
            return jsonify(message="Tên đăng nhập hoặc mật khẩu không chính xác."), 401

        account = accounts[0]
        if account.vai_tro not in (CUSTOMER_ROLE, EMPLOYEE_ROLE, ADMIN_ROLE):
            current_app.logger.error("Unknown account role for login: %s", account.vai_tro)
            return jsonify(message="Vai trò tài khoản không hợp lệ."), 403
        if (account.vai_tro == ADMIN_ROLE
                and username != current_app.config.get("ADMIN_USERNAME")):
            return jsonify(message="Tên đăng nhập hoặc mật khẩu không chính xác."), 401

        session.clear()
        session["account_id"] = account.account_id
        session["ten_dang_nhap"] = account.ten_dang_nhap
        session["ho_ten"] = account.full_name
        session["vai_tro"] = account.vai_tro
        if account.vai_tro == CUSTOMER_ROLE:
            session["ma_khach_hang"] = account.account_id
            session["email"] = account.email
            session["so_dien_thoai"] = account.so_dien_thoai
            redirect_to = "/"
        else:
            session["ma_nhan_vien"] = account.account_id
            session["ten_nhan_vien"] = account.full_name
            redirect_to = "/admin/consultations" if account.vai_tro == ADMIN_ROLE else "/employee/dashboard"
        return jsonify(ok=True, name=account.full_name, role=account.vai_tro, redirectTo=redirect_to), 200
    except Exception:
        current_app.logger.exception("CRM login failed")
        return jsonify(message="Không kết nối được database. Kiểm tra cấu hình .env và SQL Server."), 503
    finally:
        close_db(cursor, connection)


@support_bp.post("/register")
def register():
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu đăng ký không hợp lệ."), 400
    name = str(data.get("name", "")).strip()
    username = str(data.get("username", "")).strip()
    email = str(data.get("email", "")).strip()
    phone = str(data.get("phone", "")).strip()
    password = str(data.get("password", ""))
    if not all((name, username, email, phone, password)):
        return jsonify(message="Vui lòng nhập đầy đủ họ tên, tên đăng nhập, email, số điện thoại và mật khẩu."), 400
    if (len(name) > 100 or len(username) > 50 or len(email) > 100
            or len(password) < 6 or not re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", email)
            or not valid_phone(phone)):
        return jsonify(message="Thông tin không hợp lệ. Số điện thoại phải có đúng 10 chữ số và mật khẩu tối thiểu 6 ký tự."), 400

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT 1 FROM dbo.khach_hang
            WHERE ten_dang_nhap = ? OR email = ?
            UNION ALL
            SELECT 1 FROM dbo.nhan_vien
            WHERE ten_dang_nhap = ? OR email = ?
        """, (username, email, username, email))
        if cursor.fetchone():
            return jsonify(message="Tên đăng nhập hoặc email này đã được sử dụng."), 409

        cursor.execute("""
            INSERT INTO dbo.khach_hang
                (ten_dang_nhap, email, mat_khau, ho_ten, so_dien_thoai)
            OUTPUT INSERTED.ma_khach_hang
            VALUES (?, ?, ?, ?, ?)
        """, (username, email, generate_password_hash(password), name, phone))
        customer_id = cursor.fetchone()[0]
        connection.commit()
        return jsonify(ok=True, id=customer_id, message="Tài khoản khách hàng đã được tạo."), 201
    except pyodbc.IntegrityError:
        if connection:
            connection.rollback()
        return jsonify(message="Tên đăng nhập hoặc email này đã được sử dụng."), 409
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not register customer account")
        return jsonify(message="Không đăng ký được tài khoản khách hàng trong database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.get("/employees")
@admin_required
def list_employees():
    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT ma_nhan_vien, ho_ten, ten_dang_nhap, email, so_dien_thoai, vai_tro
            FROM dbo.nhan_vien
            WHERE vai_tro = ? AND dang_hoat_dong = 1
            ORDER BY ho_ten, ma_nhan_vien
        """, (EMPLOYEE_ROLE,))
        employees = [{
            "id": row.ma_nhan_vien,
            "name": row.ho_ten,
            "username": row.ten_dang_nhap,
            "email": row.email,
            "phone": row.so_dien_thoai,
            "role": row.vai_tro
        } for row in cursor.fetchall()]
        return jsonify(employees), 200
    except Exception:
        current_app.logger.exception("Could not load employee accounts")
        return jsonify(message="Không tải được tài khoản nhân viên từ database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.post("/employees")
@admin_required
def create_employee():
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu tài khoản không hợp lệ."), 400
    name = str(data.get("name", "")).strip()
    username = str(data.get("username", "")).strip()
    email = str(data.get("email", "")).strip()
    phone = str(data.get("phone", "")).strip()
    password = str(data.get("password", ""))
    if not name or not username or not email or not phone or not password:
        return jsonify(message="Nhập đầy đủ họ tên, tên đăng nhập, email, số điện thoại và mật khẩu."), 400
    if (len(name) > 100 or len(username) > 50 or len(email) > 100
            or len(password) < 6 or not re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", email)
            or not valid_phone(phone)):
        return jsonify(message="Thông tin tài khoản không hợp lệ."), 400

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT 1 FROM dbo.khach_hang WHERE ten_dang_nhap = ? OR email = ?
            UNION ALL
            SELECT 1 FROM dbo.nhan_vien WHERE ten_dang_nhap = ? OR email = ?
        """, (username, email, username, email))
        if cursor.fetchone():
            return jsonify(message="Tên đăng nhập hoặc email này đã được sử dụng."), 409
        cursor.execute("""
            INSERT INTO dbo.nhan_vien
                (ten_dang_nhap, email, mat_khau, ho_ten, so_dien_thoai, vai_tro, ngay_tao)
            OUTPUT INSERTED.ma_nhan_vien
            VALUES (?, ?, ?, ?, ?, ?, DATEADD(HOUR, 7, GETUTCDATE()))
        """, (username, email, generate_password_hash(password), name, phone, EMPLOYEE_ROLE))
        employee_id = cursor.fetchone()[0]
        connection.commit()
        return jsonify(ok=True, id=employee_id), 201
    except pyodbc.IntegrityError:
        if connection:
            connection.rollback()
        return jsonify(message="Tên đăng nhập hoặc email này đã được sử dụng."), 409
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not create employee account")
        return jsonify(message="Không tạo được tài khoản nhân viên trong database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.put("/employees/<int:employee_id>")
@admin_required
def update_employee(employee_id):
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu tài khoản không hợp lệ."), 400
    name = str(data.get("name", "")).strip()
    username = str(data.get("username", "")).strip()
    email = str(data.get("email", "")).strip()
    phone = str(data.get("phone", "")).strip()
    password = str(data.get("password", ""))
    if not name or not username or not email or not phone:
        return jsonify(message="Nhập đầy đủ họ tên, tên đăng nhập, email và số điện thoại."), 400
    if (len(name) > 100 or len(username) > 50 or len(email) > 100
            or (password and len(password) < 6)
            or not re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", email)
            or not valid_phone(phone)):
        return jsonify(message="Thông tin tài khoản không hợp lệ."), 400

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT 1 FROM dbo.nhan_vien
            WHERE ma_nhan_vien = ? AND vai_tro = ?
        """, (employee_id, EMPLOYEE_ROLE))
        if not cursor.fetchone():
            return jsonify(message="Không tìm thấy tài khoản nhân viên."), 404
        cursor.execute("""
            SELECT 1 FROM dbo.khach_hang
            WHERE (ten_dang_nhap = ? OR email = ?)
            UNION ALL
            SELECT 1 FROM dbo.nhan_vien
            WHERE (ten_dang_nhap = ? OR email = ?) AND ma_nhan_vien <> ?
        """, (username, email, username, email, employee_id))
        if cursor.fetchone():
            return jsonify(message="Tên đăng nhập hoặc email này đã được tài khoản khác sử dụng."), 409

        if password:
            cursor.execute("""
                UPDATE dbo.nhan_vien
                SET ho_ten = ?, ten_dang_nhap = ?, email = ?, so_dien_thoai = ?, mat_khau = ?
                WHERE ma_nhan_vien = ? AND vai_tro = ?
            """, (name, username, email, phone, generate_password_hash(password), employee_id, EMPLOYEE_ROLE))
        else:
            cursor.execute("""
                UPDATE dbo.nhan_vien
                SET ho_ten = ?, ten_dang_nhap = ?, email = ?, so_dien_thoai = ?
                WHERE ma_nhan_vien = ? AND vai_tro = ?
            """, (name, username, email, phone, employee_id, EMPLOYEE_ROLE))
        connection.commit()
        return jsonify(ok=True), 200
    except pyodbc.IntegrityError:
        if connection:
            connection.rollback()
        return jsonify(message="Tên đăng nhập hoặc email này đã được tài khoản khác sử dụng."), 409
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not update employee account")
        return jsonify(message="Không cập nhật được tài khoản nhân viên trong database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.delete("/employees/<int:employee_id>")
@admin_required
def delete_employee(employee_id):
    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            SELECT 1 FROM dbo.nhan_vien
            WHERE ma_nhan_vien = ? AND vai_tro = ?
        """, (employee_id, EMPLOYEE_ROLE))
        if not cursor.fetchone():
            return jsonify(message="Không tìm thấy tài khoản nhân viên."), 404
        cursor.execute("""
            SELECT COUNT(*) FROM dbo.phieu_tu_van
            WHERE ma_nhan_vien_phu_trach = ?
        """, (employee_id,))
        if cursor.fetchone()[0]:
            return jsonify(message="Không thể xóa nhân viên đang phụ trách phiếu tư vấn."), 409
        cursor.execute("""
            DELETE FROM dbo.nhan_vien
            WHERE ma_nhan_vien = ? AND vai_tro = ?
        """, (employee_id, EMPLOYEE_ROLE))
        connection.commit()
        return jsonify(ok=True), 200
    except pyodbc.IntegrityError:
        if connection:
            connection.rollback()
        return jsonify(message="Không thể xóa nhân viên đang được ghi chú chăm sóc tham chiếu."), 409
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not delete employee account")
        return jsonify(message="Không xóa được tài khoản nhân viên khỏi database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.post("/logout")
def logout():
    session.clear()
    return jsonify(ok=True), 200


@support_bp.get("/session")
@roles_required(CUSTOMER_ROLE, EMPLOYEE_ROLE, ADMIN_ROLE)
def current_session():
    return jsonify(
        name=session.get("ho_ten", session.get("ten_nhan_vien", "")),
        role=session.get("vai_tro", ""),
        email=session.get("email", ""),
        phone=session.get("so_dien_thoai", "")
    ), 200


@support_bp.post("/requests")
@roles_required(CUSTOMER_ROLE)
def create_request():
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu yêu cầu tư vấn không hợp lệ."), 400
    name = str(data.get("name", "")).strip()
    phone = str(data.get("phone", "")).strip()
    subject = str(data.get("subject", "")).strip()
    message = str(data.get("message", "")).strip()
    if not name or not subject or not message or not valid_phone(phone):
        return jsonify(message="Vui lòng nhập họ tên, số điện thoại 10 chữ số, dịch vụ và nội dung tư vấn."), 400
    if len(name) > 100 or len(subject) > 100 or len(message) > 1000:
        return jsonify(message="Một trường nhập vượt quá độ dài cho phép."), 400

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        cursor.execute("""
            INSERT INTO dbo.phieu_tu_van
                (ma_khach_hang, dich_vu, ho_ten_lien_he, sdt_lien_he, noi_dung, ngay_gui)
            OUTPUT INSERTED.ma_phieu, INSERTED.ngay_gui
            VALUES (?, ?, ?, ?, ?, DATEADD(HOUR, 7, GETUTCDATE()))
        """, (session["ma_khach_hang"], subject, name, phone, message))
        row = cursor.fetchone()
        connection.commit()
        return jsonify(ok=True, id=row[0], createdAt=format_date(row[1]),
                       message="Đã lưu yêu cầu tư vấn vào database."), 201
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not save consultation request")
        return jsonify(message="Không lưu được yêu cầu tư vấn vào database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.get("/requests")
@staff_required
def list_requests():
    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        sql = """
            SELECT p.ma_phieu, p.ho_ten_lien_he, kh.email, p.sdt_lien_he,
                    p.noi_dung, p.trang_thai, p.ngay_gui,
                   nv.ho_ten AS ten_nhan_vien,
                   note.noi_dung_ghi_chu AS phan_hoi
            FROM dbo.phieu_tu_van AS p
            INNER JOIN dbo.khach_hang AS kh
                ON kh.ma_khach_hang = p.ma_khach_hang
            LEFT JOIN dbo.nhan_vien AS nv
                ON nv.ma_nhan_vien = p.ma_nhan_vien_phu_trach
            OUTER APPLY (
                SELECT TOP (1) gc.noi_dung_ghi_chu
                FROM dbo.ghi_chu_cham_soc AS gc
                WHERE gc.ma_phieu = p.ma_phieu
                ORDER BY gc.ngay_ghi DESC, gc.ma_ghi_chu DESC
            ) AS note
        """
        if session["vai_tro"] == EMPLOYEE_ROLE:
            sql += " WHERE p.ma_nhan_vien_phu_trach = ? OR p.ma_nhan_vien_phu_trach IS NULL"
            cursor.execute(sql + " ORDER BY p.ngay_gui DESC, p.ma_phieu DESC",
                           (session["ma_nhan_vien"],))
        else:
            cursor.execute(sql + " ORDER BY p.ngay_gui DESC, p.ma_phieu DESC")
        requests = []
        for row in cursor.fetchall():
            requests.append({
                "id": row.ma_phieu,
                "name": row.ho_ten_lien_he,
                "phone": row.sdt_lien_he,
                "email": row.email,
                
                "message": row.noi_dung,
                "reply": row.phan_hoi or "",
                "createdAt": format_date(row.ngay_gui),
                "status": "pending" if row.trang_thai == "Chưa tư vấn" else "replied",
                "assignedTo": row.ten_nhan_vien or ""
            })
        return jsonify(requests), 200
    except Exception:
        current_app.logger.exception("Could not load consultation requests")
        return jsonify(message="Không tải được phiếu tư vấn từ database."), 503
    finally:
        close_db(cursor, connection)


@support_bp.put("/requests/<int:request_id>")
@staff_required
def update_request(request_id):
    data = request.get_json(silent=True)
    if not isinstance(data, dict):
        return jsonify(message="Dữ liệu cập nhật không hợp lệ."), 400
    reply = str(data.get("reply", "")).strip()
    status = str(data.get("status", "pending"))
    if status not in {"pending", "replied"}:
        return jsonify(message="Trạng thái không hợp lệ."), 400
    if len(reply) > 1000:
        return jsonify(message="Ghi chú tối đa 1.000 ký tự."), 400

    connection = None
    cursor = None
    try:
        connection = get_connection()
        cursor = connection.cursor()
        employee_id = session.get("ma_nhan_vien")
        if session["vai_tro"] == EMPLOYEE_ROLE:
            cursor.execute("""
                UPDATE dbo.phieu_tu_van
                SET trang_thai = ?,
                    ma_nhan_vien_phu_trach = COALESCE(ma_nhan_vien_phu_trach, ?)
                WHERE ma_phieu = ?
                  AND (ma_nhan_vien_phu_trach = ? OR ma_nhan_vien_phu_trach IS NULL)
            """, ("Chưa tư vấn" if status == "pending" else "Đã chốt",
                  employee_id, request_id, employee_id))
        else:
            cursor.execute("""
                UPDATE dbo.phieu_tu_van
                SET trang_thai = ?
                WHERE ma_phieu = ?
            """, ("Chưa tư vấn" if status == "pending" else "Đã chốt", request_id))
        if cursor.rowcount == 0:
            connection.rollback()
            return jsonify(message="Không tìm thấy phiếu tư vấn hoặc phiếu đã được nhân viên khác nhận."), 404

        if reply:
            cursor.execute("""
                INSERT INTO dbo.ghi_chu_cham_soc (ma_phieu, ma_nhan_vien, noi_dung_ghi_chu, ngay_ghi)
                VALUES (?, ?, ?, DATEADD(HOUR, 7, GETUTCDATE()))
            """, (request_id, employee_id, reply))
        connection.commit()
        return jsonify(ok=True), 200
    except Exception:
        if connection:
            connection.rollback()
        current_app.logger.exception("Could not update consultation request")
        return jsonify(message="Không lưu được trạng thái hoặc ghi chú chăm sóc vào database."), 503
    finally:
        close_db(cursor, connection)
