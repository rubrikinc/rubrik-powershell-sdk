// ObjectSpecificConfigsInput.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region ObjectSpecificConfigsInput

    public class ObjectSpecificConfigsInput: IInput
    {
        #region members

        //      C# -> SapHanaConfigInput? SapHanaConfigInput
        // GraphQL -> sapHanaConfigInput: SapHanaConfigInput (input)
        [JsonProperty("sapHanaConfigInput")]
        public SapHanaConfigInput? SapHanaConfigInput { get; set; }

        //      C# -> AwsRdsConfigInput? AwsRdsConfigInput
        // GraphQL -> awsRdsConfigInput: AwsRdsConfigInput (input)
        [JsonProperty("awsRdsConfigInput")]
        public AwsRdsConfigInput? AwsRdsConfigInput { get; set; }

        //      C# -> VmwareVmConfigInput? VmwareVmConfigInput
        // GraphQL -> vmwareVmConfigInput: VmwareVmConfigInput (input)
        [JsonProperty("vmwareVmConfigInput")]
        public VmwareVmConfigInput? VmwareVmConfigInput { get; set; }

        //      C# -> AzureSqlDatabaseDbConfigInput? AzureSqlDatabaseDbConfigInput
        // GraphQL -> azureSqlDatabaseDbConfigInput: AzureSqlDatabaseDbConfigInput (input)
        [JsonProperty("azureSqlDatabaseDbConfigInput")]
        public AzureSqlDatabaseDbConfigInput? AzureSqlDatabaseDbConfigInput { get; set; }

        //      C# -> AzureSqlManagedInstanceDbConfigInput? AzureSqlManagedInstanceDbConfigInput
        // GraphQL -> azureSqlManagedInstanceDbConfigInput: AzureSqlManagedInstanceDbConfigInput (input)
        [JsonProperty("azureSqlManagedInstanceDbConfigInput")]
        public AzureSqlManagedInstanceDbConfigInput? AzureSqlManagedInstanceDbConfigInput { get; set; }

        //      C# -> Db2ConfigInput? Db2ConfigInput
        // GraphQL -> db2ConfigInput: Db2ConfigInput (input)
        [JsonProperty("db2ConfigInput")]
        public Db2ConfigInput? Db2ConfigInput { get; set; }

        //      C# -> MssqlConfigInput? MssqlConfigInput
        // GraphQL -> mssqlConfigInput: MssqlConfigInput (input)
        [JsonProperty("mssqlConfigInput")]
        public MssqlConfigInput? MssqlConfigInput { get; set; }

        //      C# -> OracleConfigInput? OracleConfigInput
        // GraphQL -> oracleConfigInput: OracleConfigInput (input)
        [JsonProperty("oracleConfigInput")]
        public OracleConfigInput? OracleConfigInput { get; set; }

        //      C# -> MongoConfigInput? MongoConfigInput
        // GraphQL -> mongoConfigInput: MongoConfigInput (input)
        [JsonProperty("mongoConfigInput")]
        public MongoConfigInput? MongoConfigInput { get; set; }

        //      C# -> AzureBlobConfigInput? AzureBlobConfigInput
        // GraphQL -> azureBlobConfigInput: AzureBlobConfigInput (input)
        [JsonProperty("azureBlobConfigInput")]
        public AzureBlobConfigInput? AzureBlobConfigInput { get; set; }

        //      C# -> AwsNativeS3SlaConfigInput? AwsNativeS3SlaConfigInput
        // GraphQL -> awsNativeS3SlaConfigInput: AwsNativeS3SlaConfigInput (input)
        [JsonProperty("awsNativeS3SlaConfigInput")]
        public AwsNativeS3SlaConfigInput? AwsNativeS3SlaConfigInput { get; set; }

        //      C# -> ManagedVolumeSlaConfigInput? ManagedVolumeSlaConfigInput
        // GraphQL -> managedVolumeSlaConfigInput: ManagedVolumeSlaConfigInput (input)
        [JsonProperty("managedVolumeSlaConfigInput")]
        public ManagedVolumeSlaConfigInput? ManagedVolumeSlaConfigInput { get; set; }

        //      C# -> PostgresDbClusterSlaConfigInput? PostgresDbClusterSlaConfigInput
        // GraphQL -> postgresDbClusterSlaConfigInput: PostgresDbClusterSlaConfigInput (input)
        [JsonProperty("postgresDbClusterSlaConfigInput")]
        public PostgresDbClusterSlaConfigInput? PostgresDbClusterSlaConfigInput { get; set; }

        //      C# -> MysqldbSlaConfigInput? MysqldbConfigInput
        // GraphQL -> mysqldbConfigInput: MysqldbSlaConfigInput (input)
        [JsonProperty("mysqldbConfigInput")]
        public MysqldbSlaConfigInput? MysqldbConfigInput { get; set; }

        //      C# -> NcdConfigInput? NcdConfigInput
        // GraphQL -> ncdConfigInput: NcdConfigInput (input)
        [JsonProperty("ncdConfigInput")]
        public NcdConfigInput? NcdConfigInput { get; set; }

        //      C# -> InformixSlaConfigInput? InformixConfigInput
        // GraphQL -> informixConfigInput: InformixSlaConfigInput (input)
        [JsonProperty("informixConfigInput")]
        public InformixSlaConfigInput? InformixConfigInput { get; set; }

        //      C# -> GcpCloudSqlConfigInput? GcpCloudSqlConfigInput
        // GraphQL -> gcpCloudSqlConfigInput: GcpCloudSqlConfigInput (input)
        [JsonProperty("gcpCloudSqlConfigInput")]
        public GcpCloudSqlConfigInput? GcpCloudSqlConfigInput { get; set; }

        //      C# -> AwsNativeDynamoDbSlaConfigInput? AwsNativeDynamoDbSlaConfigInput
        // GraphQL -> awsNativeDynamoDbSlaConfigInput: AwsNativeDynamoDbSlaConfigInput (input)
        [JsonProperty("awsNativeDynamoDbSlaConfigInput")]
        public AwsNativeDynamoDbSlaConfigInput? AwsNativeDynamoDbSlaConfigInput { get; set; }

        //      C# -> AzurePostgresFlexibleServerConfigInput? AzurePostgresFlexibleServerConfigInput
        // GraphQL -> azurePostgresFlexibleServerConfigInput: AzurePostgresFlexibleServerConfigInput (input)
        [JsonProperty("azurePostgresFlexibleServerConfigInput")]
        public AzurePostgresFlexibleServerConfigInput? AzurePostgresFlexibleServerConfigInput { get; set; }

        //      C# -> MariadbSlaConfigInput? MariadbConfigInput
        // GraphQL -> mariadbConfigInput: MariadbSlaConfigInput (input)
        [JsonProperty("mariadbConfigInput")]
        public MariadbSlaConfigInput? MariadbConfigInput { get; set; }

        //      C# -> IcebergSlaConfigInput? IcebergSlaConfigInput
        // GraphQL -> icebergSlaConfigInput: IcebergSlaConfigInput (input)
        [JsonProperty("icebergSlaConfigInput")]
        public IcebergSlaConfigInput? IcebergSlaConfigInput { get; set; }

        //      C# -> IrisdbSlaConfigInput? IrisdbConfigInput
        // GraphQL -> irisdbConfigInput: IrisdbSlaConfigInput (input)
        [JsonProperty("irisdbConfigInput")]
        public IrisdbSlaConfigInput? IrisdbConfigInput { get; set; }

        //      C# -> GithubSlaConfigInput? GithubSlaConfigInput
        // GraphQL -> githubSlaConfigInput: GithubSlaConfigInput (input)
        [JsonProperty("githubSlaConfigInput")]
        public GithubSlaConfigInput? GithubSlaConfigInput { get; set; }

        //      C# -> AzureCosmosNosqlConfigInput? AzureCosmosNosqlConfigInput
        // GraphQL -> azureCosmosNosqlConfigInput: AzureCosmosNosqlConfigInput (input)
        [JsonProperty("azureCosmosNosqlConfigInput")]
        public AzureCosmosNosqlConfigInput? AzureCosmosNosqlConfigInput { get; set; }

        //      C# -> K8sPostgresDbClusterSlaConfigInput? K8sPostgresDbClusterSlaConfigInput
        // GraphQL -> k8sPostgresDbClusterSlaConfigInput: K8sPostgresDbClusterSlaConfigInput (input)
        [JsonProperty("k8sPostgresDbClusterSlaConfigInput")]
        public K8sPostgresDbClusterSlaConfigInput? K8sPostgresDbClusterSlaConfigInput { get; set; }


        #endregion

    
        #region methods
        public dynamic GetInputObject()
        {
            IDictionary<string, object> d = new System.Dynamic.ExpandoObject();

            var properties = GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (var propertyInfo in properties)
            {
                var value = propertyInfo.GetValue(this);
                var defaultValue = propertyInfo.PropertyType.IsValueType ? Activator.CreateInstance(propertyInfo.PropertyType) : null;

                var requiredProp = propertyInfo.GetCustomAttributes(typeof(JsonRequiredAttribute), false).Length > 0;

                if (requiredProp || value != defaultValue)
                {
                    d[propertyInfo.Name] = value;
                }
            }
            return d;
        }
        #endregion

    } // class ObjectSpecificConfigsInput
    #endregion

} // namespace RubrikSecurityCloud.Types