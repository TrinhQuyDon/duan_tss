<<<<<<< HEAD
# CRM Care

CRM Care uses SQL Server database `CRM_DB2` and the four tables `dbo.nhan_vien`,
`dbo.khach_hang`, `dbo.phieu_tu_van`, and `dbo.ghi_chu_cham_soc`.

## Setup

1. Install SQL Server ODBC Driver 18 and Python dependencies:

   ```powershell
   python -m pip install -r requirements.txt
   ```

2. Configure `DB_SERVER`, `DB_NAME=CRM_DB2`, and SQL credentials in `.env`.
   Keep `SECRET_KEY` and SQL passwords in `.env`; do not commit them. Leave
   `DB_USER` and `DB_PASSWORD` empty to use Windows Authentication.
3. Select `CRM_DB2` in SQL Server Management Studio and run
   `database/create_tables.sql` if any of the four tables or indexes are missing.
   The script does not create a database, alter existing tables, or delete data.
4. Configure the fixed admin account once with `ADMIN_NAME`, `ADMIN_USERNAME`,
   `ADMIN_EMAIL`, `ADMIN_PHONE`, and `ADMIN_PASSWORD` in `.env`, then run
   `python create_admin.py`. Running it again updates that same admin account;
   it does not create another administrator. The database script also installs
   a unique filtered index to reject a second admin.
5. In separate terminals, from this directory, start the Flask API and Angular:

   ```powershell
   npm run backend
   npm start
   ```

   Open `http://localhost:4200`. The Angular development proxy forwards `/api`
   requests to Flask on port 5000.

## Accounts and access

- Customer registrations are stored in `dbo.khach_hang`.
- Employees and administrators are stored in `dbo.nhan_vien`; `vai_tro` must be
  `Nhân viên` or `Quản trị viên`.
- Customers register from the login screen, and only administrators can create
  employee accounts from the admin page. The admin account is initialized from
  `.env` and its configured username is the only permitted admin login.
- Login checks both account tables and routes customers to `/`, employees to
  `/employee/dashboard`, and administrators to `/admin/consultations`.
- Angular route guards and Flask API authorization restrict each role to its
  own pages and API operations. Employees may process unassigned consultation
  requests; saving a request assigns it to that employee.
- Account passwords are stored as Werkzeug password hashes in `mat_khau`.

## Database mapping

- The customer consultation form creates `phieu_tu_van` rows linked to the
  logged-in customer. Service, contact name/phone, request text, status, and
  timestamps map to the columns in that table.
- Admin and employee request lists join the customer and assigned employee
  tables. Replies are saved as `ghi_chu_cham_soc` records.
- `SUPPORT_EMAIL` controls the optional contact address shown in the UI.
=======
# duan_tss
>>>>>>> d9fe8476aa80acc6658f5184f41b96376afa4479
