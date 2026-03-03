using HelloWorld;

IDatabaseHelper databaseHelper = new PostgresHelper();
databaseHelper.CreateDatabase();
databaseHelper.ExecuteNonQuery("INSERT INTO log VALUES ('Non-Query Test');");
databaseHelper.ExecuteQuery("SELECT 'Query Test'");

var childClassObject = new ChildClass();
childClassObject.Method1();  // Что должен печатать Method1() ???