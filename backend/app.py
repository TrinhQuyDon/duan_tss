
from flask import Flask
import os
from pathlib import Path
from flask import send_from_directory
from dotenv import load_dotenv

from backend.routes.support import support_bp

load_dotenv()

app = Flask(__name__)

app.secret_key = os.getenv("SECRET_KEY")
app.config["SUPPORT_EMAIL"] = os.getenv("SUPPORT_EMAIL", "")
app.config["ADMIN_USERNAME"] = os.getenv("ADMIN_USERNAME", "")
app.config["SESSION_COOKIE_HTTPONLY"] = True
app.config["SESSION_COOKIE_SAMESITE"] = "Lax"

app.register_blueprint(support_bp)

CUSTOMER_SUPPORT_DIR = Path(__file__).resolve().parents[2] / "CustomerSupport"


@app.route("/support/")
def customer_support_home():
    return send_from_directory(str(CUSTOMER_SUPPORT_DIR), "index.html")


@app.route("/support/<path:filename>")
def customer_support_files(filename):
    return send_from_directory(str(CUSTOMER_SUPPORT_DIR), filename)

if __name__ == "__main__":
    app.run(debug=True)
