
from backend.database import get_connection

try:
    connection = get_connection()

    cursor = connection.cursor()
    cursor.execute("SELECT DB_NAME()")

    database_name = cursor.fetchone()[0]

    print("KET NOI SQL SERVER THANH CONG!")
    print("Database:", database_name)

    cursor.close()
    connection.close()

except Exception as e:
    print("KET NOI THAT BAI!")
    print("Loi:", e)
