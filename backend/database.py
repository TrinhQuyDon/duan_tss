
import os
import pyodbc
from dotenv import load_dotenv

# Đọc cấu hình từ file .env
load_dotenv()

def get_connection():
    server = os.getenv("DB_SERVER")
    database = os.getenv("DB_NAME")
    driver = os.getenv("DB_DRIVER", "ODBC Driver 18 for SQL Server")
    trust_cert = os.getenv("DB_TRUST_CERT", "yes")
    username = os.getenv("DB_USER")
    password = os.getenv("DB_PASSWORD")

    if not server or not database:
        raise RuntimeError("Cần cấu hình DB_SERVER và DB_NAME trong file .env.")
    if bool(username) != bool(password):
        raise RuntimeError("Cần cấu hình đồng thời DB_USER và DB_PASSWORD, hoặc bỏ cả hai để dùng Windows Authentication.")

    if username and password:
        escaped_password = "{" + password.replace("}", "}}") + "}"
        authentication = f"UID={username};PWD={escaped_password};"
    else:
        authentication = "Trusted_Connection=yes;"

    connection_string = (
        f"DRIVER={{{driver}}};"
        f"SERVER={server};"
        f"DATABASE={database};"
        f"{authentication}"
        "Encrypt=yes;"
        f"TrustServerCertificate={trust_cert};"
    )

    connection = pyodbc.connect(connection_string)

    return connection
