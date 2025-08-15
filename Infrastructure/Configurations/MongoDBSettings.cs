namespace u_navigator_backend.Infrastructure.Configurations

{
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string UserDatabaseName { get; set; } = string.Empty;
        public string PostsDatabaseName { get; set; } = string.Empty;
        
        public string DegreeDataDatabaseName { get; set; } = string.Empty;
        public string ResultDataDatabaseName { get; set; } = string.Empty;
    }
}
