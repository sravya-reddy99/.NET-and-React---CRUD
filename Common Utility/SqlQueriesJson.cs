namespace Crud_Operation.Common_Utility
{
    public class SqlQueriesJson
    {
        static IConfiguration _sqlConfiguration = new ConfigurationBuilder().AddJsonFile("SqlQueries.json", true, true).Build();

        public static string CreateRecord { get { return _sqlConfiguration["Queries:CreateRecord"];  } }
    }
}
