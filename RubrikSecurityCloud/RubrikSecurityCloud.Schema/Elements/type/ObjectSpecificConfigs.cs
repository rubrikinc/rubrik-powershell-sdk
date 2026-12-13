// ObjectSpecificConfigs.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Reflection;
using System.Text.RegularExpressions;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region ObjectSpecificConfigs
    public class ObjectSpecificConfigs: BaseType
    {
        #region members

        //      C# -> AwsNativeDynamoDbSlaConfig? AwsNativeDynamoDbSlaConfig
        // GraphQL -> awsNativeDynamoDbSlaConfig: AwsNativeDynamoDbSlaConfig (type)
        [JsonProperty("awsNativeDynamoDbSlaConfig")]
        public AwsNativeDynamoDbSlaConfig? AwsNativeDynamoDbSlaConfig { get; set; }

        //      C# -> AwsNativeS3SlaConfig? AwsNativeS3SlaConfig
        // GraphQL -> awsNativeS3SlaConfig: AwsNativeS3SlaConfig (type)
        [JsonProperty("awsNativeS3SlaConfig")]
        public AwsNativeS3SlaConfig? AwsNativeS3SlaConfig { get; set; }

        //      C# -> AwsRdsConfig? AwsRdsConfig
        // GraphQL -> awsRdsConfig: AwsRdsConfig (type)
        [JsonProperty("awsRdsConfig")]
        public AwsRdsConfig? AwsRdsConfig { get; set; }

        //      C# -> AzureBlobConfig? AzureBlobConfig
        // GraphQL -> azureBlobConfig: AzureBlobConfig (type)
        [JsonProperty("azureBlobConfig")]
        public AzureBlobConfig? AzureBlobConfig { get; set; }

        //      C# -> AzureCosmosNosqlConfig? AzureCosmosNosqlConfig
        // GraphQL -> azureCosmosNosqlConfig: AzureCosmosNosqlConfig (type)
        [JsonProperty("azureCosmosNosqlConfig")]
        public AzureCosmosNosqlConfig? AzureCosmosNosqlConfig { get; set; }

        //      C# -> AzurePostgresFlexibleServerConfig? AzurePostgresFlexibleServerConfig
        // GraphQL -> azurePostgresFlexibleServerConfig: AzurePostgresFlexibleServerConfig (type)
        [JsonProperty("azurePostgresFlexibleServerConfig")]
        public AzurePostgresFlexibleServerConfig? AzurePostgresFlexibleServerConfig { get; set; }

        //      C# -> AzureSqlDatabaseDbConfig? AzureSqlDatabaseDbConfig
        // GraphQL -> azureSqlDatabaseDbConfig: AzureSqlDatabaseDbConfig (type)
        [JsonProperty("azureSqlDatabaseDbConfig")]
        public AzureSqlDatabaseDbConfig? AzureSqlDatabaseDbConfig { get; set; }

        //      C# -> AzureSqlManagedInstanceDbConfig? AzureSqlManagedInstanceDbConfig
        // GraphQL -> azureSqlManagedInstanceDbConfig: AzureSqlManagedInstanceDbConfig (type)
        [JsonProperty("azureSqlManagedInstanceDbConfig")]
        public AzureSqlManagedInstanceDbConfig? AzureSqlManagedInstanceDbConfig { get; set; }

        //      C# -> Db2Config? Db2Config
        // GraphQL -> db2Config: Db2Config (type)
        [JsonProperty("db2Config")]
        public Db2Config? Db2Config { get; set; }

        //      C# -> GcpCloudSqlConfig? GcpCloudSqlConfig
        // GraphQL -> gcpCloudSqlConfig: GcpCloudSqlConfig (type)
        [JsonProperty("gcpCloudSqlConfig")]
        public GcpCloudSqlConfig? GcpCloudSqlConfig { get; set; }

        //      C# -> GithubSlaConfig? GithubSlaConfig
        // GraphQL -> githubSlaConfig: GithubSlaConfig (type)
        [JsonProperty("githubSlaConfig")]
        public GithubSlaConfig? GithubSlaConfig { get; set; }

        //      C# -> IcebergSlaConfig? IcebergSlaConfig
        // GraphQL -> icebergSlaConfig: IcebergSlaConfig (type)
        [JsonProperty("icebergSlaConfig")]
        public IcebergSlaConfig? IcebergSlaConfig { get; set; }

        //      C# -> InformixSlaConfig? InformixSlaConfig
        // GraphQL -> informixSlaConfig: InformixSlaConfig (type)
        [JsonProperty("informixSlaConfig")]
        public InformixSlaConfig? InformixSlaConfig { get; set; }

        //      C# -> IrisdbSlaConfig? IrisdbSlaConfig
        // GraphQL -> irisdbSlaConfig: IrisdbSlaConfig (type)
        [JsonProperty("irisdbSlaConfig")]
        public IrisdbSlaConfig? IrisdbSlaConfig { get; set; }

        //      C# -> K8sPostgresDbClusterSlaConfig? K8sPostgresDbClusterSlaConfig
        // GraphQL -> k8sPostgresDbClusterSlaConfig: K8sPostgresDbClusterSlaConfig (type)
        [JsonProperty("k8sPostgresDbClusterSlaConfig")]
        public K8sPostgresDbClusterSlaConfig? K8sPostgresDbClusterSlaConfig { get; set; }

        //      C# -> ManagedVolumeSlaConfig? ManagedVolumeSlaConfig
        // GraphQL -> managedVolumeSlaConfig: ManagedVolumeSlaConfig (type)
        [JsonProperty("managedVolumeSlaConfig")]
        public ManagedVolumeSlaConfig? ManagedVolumeSlaConfig { get; set; }

        //      C# -> MariadbSlaConfig? MariadbSlaConfig
        // GraphQL -> mariadbSlaConfig: MariadbSlaConfig (type)
        [JsonProperty("mariadbSlaConfig")]
        public MariadbSlaConfig? MariadbSlaConfig { get; set; }

        //      C# -> MongoConfig? MongoConfig
        // GraphQL -> mongoConfig: MongoConfig (type)
        [JsonProperty("mongoConfig")]
        public MongoConfig? MongoConfig { get; set; }

        //      C# -> MssqlConfig? MssqlConfig
        // GraphQL -> mssqlConfig: MssqlConfig (type)
        [JsonProperty("mssqlConfig")]
        public MssqlConfig? MssqlConfig { get; set; }

        //      C# -> MysqldbSlaConfig? MysqldbSlaConfig
        // GraphQL -> mysqldbSlaConfig: MysqldbSlaConfig (type)
        [JsonProperty("mysqldbSlaConfig")]
        public MysqldbSlaConfig? MysqldbSlaConfig { get; set; }

        //      C# -> NcdSlaConfig? NcdSlaConfig
        // GraphQL -> ncdSlaConfig: NcdSlaConfig (type)
        [JsonProperty("ncdSlaConfig")]
        public NcdSlaConfig? NcdSlaConfig { get; set; }

        //      C# -> OracleConfig? OracleConfig
        // GraphQL -> oracleConfig: OracleConfig (type)
        [JsonProperty("oracleConfig")]
        public OracleConfig? OracleConfig { get; set; }

        //      C# -> PostgresDbClusterSlaConfig? PostgresDbClusterSlaConfig
        // GraphQL -> postgresDbClusterSlaConfig: PostgresDbClusterSlaConfig (type)
        [JsonProperty("postgresDbClusterSlaConfig")]
        public PostgresDbClusterSlaConfig? PostgresDbClusterSlaConfig { get; set; }

        //      C# -> SapHanaConfig? SapHanaConfig
        // GraphQL -> sapHanaConfig: SapHanaConfig (type)
        [JsonProperty("sapHanaConfig")]
        public SapHanaConfig? SapHanaConfig { get; set; }

        //      C# -> VmwareVmConfig? VmwareVmConfig
        // GraphQL -> vmwareVmConfig: VmwareVmConfig (type)
        [JsonProperty("vmwareVmConfig")]
        public VmwareVmConfig? VmwareVmConfig { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ObjectSpecificConfigs";
    }

    public ObjectSpecificConfigs Set(
        AwsNativeDynamoDbSlaConfig? AwsNativeDynamoDbSlaConfig = null,
        AwsNativeS3SlaConfig? AwsNativeS3SlaConfig = null,
        AwsRdsConfig? AwsRdsConfig = null,
        AzureBlobConfig? AzureBlobConfig = null,
        AzureCosmosNosqlConfig? AzureCosmosNosqlConfig = null,
        AzurePostgresFlexibleServerConfig? AzurePostgresFlexibleServerConfig = null,
        AzureSqlDatabaseDbConfig? AzureSqlDatabaseDbConfig = null,
        AzureSqlManagedInstanceDbConfig? AzureSqlManagedInstanceDbConfig = null,
        Db2Config? Db2Config = null,
        GcpCloudSqlConfig? GcpCloudSqlConfig = null,
        GithubSlaConfig? GithubSlaConfig = null,
        IcebergSlaConfig? IcebergSlaConfig = null,
        InformixSlaConfig? InformixSlaConfig = null,
        IrisdbSlaConfig? IrisdbSlaConfig = null,
        K8sPostgresDbClusterSlaConfig? K8sPostgresDbClusterSlaConfig = null,
        ManagedVolumeSlaConfig? ManagedVolumeSlaConfig = null,
        MariadbSlaConfig? MariadbSlaConfig = null,
        MongoConfig? MongoConfig = null,
        MssqlConfig? MssqlConfig = null,
        MysqldbSlaConfig? MysqldbSlaConfig = null,
        NcdSlaConfig? NcdSlaConfig = null,
        OracleConfig? OracleConfig = null,
        PostgresDbClusterSlaConfig? PostgresDbClusterSlaConfig = null,
        SapHanaConfig? SapHanaConfig = null,
        VmwareVmConfig? VmwareVmConfig = null
    ) 
    {
        if ( AwsNativeDynamoDbSlaConfig != null ) {
            this.AwsNativeDynamoDbSlaConfig = AwsNativeDynamoDbSlaConfig;
        }
        if ( AwsNativeS3SlaConfig != null ) {
            this.AwsNativeS3SlaConfig = AwsNativeS3SlaConfig;
        }
        if ( AwsRdsConfig != null ) {
            this.AwsRdsConfig = AwsRdsConfig;
        }
        if ( AzureBlobConfig != null ) {
            this.AzureBlobConfig = AzureBlobConfig;
        }
        if ( AzureCosmosNosqlConfig != null ) {
            this.AzureCosmosNosqlConfig = AzureCosmosNosqlConfig;
        }
        if ( AzurePostgresFlexibleServerConfig != null ) {
            this.AzurePostgresFlexibleServerConfig = AzurePostgresFlexibleServerConfig;
        }
        if ( AzureSqlDatabaseDbConfig != null ) {
            this.AzureSqlDatabaseDbConfig = AzureSqlDatabaseDbConfig;
        }
        if ( AzureSqlManagedInstanceDbConfig != null ) {
            this.AzureSqlManagedInstanceDbConfig = AzureSqlManagedInstanceDbConfig;
        }
        if ( Db2Config != null ) {
            this.Db2Config = Db2Config;
        }
        if ( GcpCloudSqlConfig != null ) {
            this.GcpCloudSqlConfig = GcpCloudSqlConfig;
        }
        if ( GithubSlaConfig != null ) {
            this.GithubSlaConfig = GithubSlaConfig;
        }
        if ( IcebergSlaConfig != null ) {
            this.IcebergSlaConfig = IcebergSlaConfig;
        }
        if ( InformixSlaConfig != null ) {
            this.InformixSlaConfig = InformixSlaConfig;
        }
        if ( IrisdbSlaConfig != null ) {
            this.IrisdbSlaConfig = IrisdbSlaConfig;
        }
        if ( K8sPostgresDbClusterSlaConfig != null ) {
            this.K8sPostgresDbClusterSlaConfig = K8sPostgresDbClusterSlaConfig;
        }
        if ( ManagedVolumeSlaConfig != null ) {
            this.ManagedVolumeSlaConfig = ManagedVolumeSlaConfig;
        }
        if ( MariadbSlaConfig != null ) {
            this.MariadbSlaConfig = MariadbSlaConfig;
        }
        if ( MongoConfig != null ) {
            this.MongoConfig = MongoConfig;
        }
        if ( MssqlConfig != null ) {
            this.MssqlConfig = MssqlConfig;
        }
        if ( MysqldbSlaConfig != null ) {
            this.MysqldbSlaConfig = MysqldbSlaConfig;
        }
        if ( NcdSlaConfig != null ) {
            this.NcdSlaConfig = NcdSlaConfig;
        }
        if ( OracleConfig != null ) {
            this.OracleConfig = OracleConfig;
        }
        if ( PostgresDbClusterSlaConfig != null ) {
            this.PostgresDbClusterSlaConfig = PostgresDbClusterSlaConfig;
        }
        if ( SapHanaConfig != null ) {
            this.SapHanaConfig = SapHanaConfig;
        }
        if ( VmwareVmConfig != null ) {
            this.VmwareVmConfig = VmwareVmConfig;
        }
        return this;
    }

        //[JsonIgnore]
    // AsFieldSpec returns a string that denotes what
    // fields are not null, recursively for non-scalar fields.
    public override string AsFieldSpec(FieldSpecConfig? conf=null)
    {
        conf=(conf==null)?new FieldSpecConfig():conf;
        if (this.IsComposite() && ! conf.IgnoreComposition) {
            return InterfaceHelper.CompositeAsFieldSpec((BaseType)this, conf);
        }
        string ind = conf.IndentStr();
        string s = "";
        //      C# -> AwsNativeDynamoDbSlaConfig? AwsNativeDynamoDbSlaConfig
        // GraphQL -> awsNativeDynamoDbSlaConfig: AwsNativeDynamoDbSlaConfig (type)
        if (this.AwsNativeDynamoDbSlaConfig != null) {
            var fspec = this.AwsNativeDynamoDbSlaConfig.AsFieldSpec(conf.Child("awsNativeDynamoDbSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsNativeDynamoDbSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AwsNativeS3SlaConfig? AwsNativeS3SlaConfig
        // GraphQL -> awsNativeS3SlaConfig: AwsNativeS3SlaConfig (type)
        if (this.AwsNativeS3SlaConfig != null) {
            var fspec = this.AwsNativeS3SlaConfig.AsFieldSpec(conf.Child("awsNativeS3SlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsNativeS3SlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AwsRdsConfig? AwsRdsConfig
        // GraphQL -> awsRdsConfig: AwsRdsConfig (type)
        if (this.AwsRdsConfig != null) {
            var fspec = this.AwsRdsConfig.AsFieldSpec(conf.Child("awsRdsConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsRdsConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AzureBlobConfig? AzureBlobConfig
        // GraphQL -> azureBlobConfig: AzureBlobConfig (type)
        if (this.AzureBlobConfig != null) {
            var fspec = this.AzureBlobConfig.AsFieldSpec(conf.Child("azureBlobConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "azureBlobConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AzureCosmosNosqlConfig? AzureCosmosNosqlConfig
        // GraphQL -> azureCosmosNosqlConfig: AzureCosmosNosqlConfig (type)
        if (this.AzureCosmosNosqlConfig != null) {
            var fspec = this.AzureCosmosNosqlConfig.AsFieldSpec(conf.Child("azureCosmosNosqlConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "azureCosmosNosqlConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AzurePostgresFlexibleServerConfig? AzurePostgresFlexibleServerConfig
        // GraphQL -> azurePostgresFlexibleServerConfig: AzurePostgresFlexibleServerConfig (type)
        if (this.AzurePostgresFlexibleServerConfig != null) {
            var fspec = this.AzurePostgresFlexibleServerConfig.AsFieldSpec(conf.Child("azurePostgresFlexibleServerConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "azurePostgresFlexibleServerConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AzureSqlDatabaseDbConfig? AzureSqlDatabaseDbConfig
        // GraphQL -> azureSqlDatabaseDbConfig: AzureSqlDatabaseDbConfig (type)
        if (this.AzureSqlDatabaseDbConfig != null) {
            var fspec = this.AzureSqlDatabaseDbConfig.AsFieldSpec(conf.Child("azureSqlDatabaseDbConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "azureSqlDatabaseDbConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AzureSqlManagedInstanceDbConfig? AzureSqlManagedInstanceDbConfig
        // GraphQL -> azureSqlManagedInstanceDbConfig: AzureSqlManagedInstanceDbConfig (type)
        if (this.AzureSqlManagedInstanceDbConfig != null) {
            var fspec = this.AzureSqlManagedInstanceDbConfig.AsFieldSpec(conf.Child("azureSqlManagedInstanceDbConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "azureSqlManagedInstanceDbConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> Db2Config? Db2Config
        // GraphQL -> db2Config: Db2Config (type)
        if (this.Db2Config != null) {
            var fspec = this.Db2Config.AsFieldSpec(conf.Child("db2Config"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "db2Config" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> GcpCloudSqlConfig? GcpCloudSqlConfig
        // GraphQL -> gcpCloudSqlConfig: GcpCloudSqlConfig (type)
        if (this.GcpCloudSqlConfig != null) {
            var fspec = this.GcpCloudSqlConfig.AsFieldSpec(conf.Child("gcpCloudSqlConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "gcpCloudSqlConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> GithubSlaConfig? GithubSlaConfig
        // GraphQL -> githubSlaConfig: GithubSlaConfig (type)
        if (this.GithubSlaConfig != null) {
            var fspec = this.GithubSlaConfig.AsFieldSpec(conf.Child("githubSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "githubSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> IcebergSlaConfig? IcebergSlaConfig
        // GraphQL -> icebergSlaConfig: IcebergSlaConfig (type)
        if (this.IcebergSlaConfig != null) {
            var fspec = this.IcebergSlaConfig.AsFieldSpec(conf.Child("icebergSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "icebergSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> InformixSlaConfig? InformixSlaConfig
        // GraphQL -> informixSlaConfig: InformixSlaConfig (type)
        if (this.InformixSlaConfig != null) {
            var fspec = this.InformixSlaConfig.AsFieldSpec(conf.Child("informixSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "informixSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> IrisdbSlaConfig? IrisdbSlaConfig
        // GraphQL -> irisdbSlaConfig: IrisdbSlaConfig (type)
        if (this.IrisdbSlaConfig != null) {
            var fspec = this.IrisdbSlaConfig.AsFieldSpec(conf.Child("irisdbSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "irisdbSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> K8sPostgresDbClusterSlaConfig? K8sPostgresDbClusterSlaConfig
        // GraphQL -> k8sPostgresDbClusterSlaConfig: K8sPostgresDbClusterSlaConfig (type)
        if (this.K8sPostgresDbClusterSlaConfig != null) {
            var fspec = this.K8sPostgresDbClusterSlaConfig.AsFieldSpec(conf.Child("k8sPostgresDbClusterSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "k8sPostgresDbClusterSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ManagedVolumeSlaConfig? ManagedVolumeSlaConfig
        // GraphQL -> managedVolumeSlaConfig: ManagedVolumeSlaConfig (type)
        if (this.ManagedVolumeSlaConfig != null) {
            var fspec = this.ManagedVolumeSlaConfig.AsFieldSpec(conf.Child("managedVolumeSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "managedVolumeSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> MariadbSlaConfig? MariadbSlaConfig
        // GraphQL -> mariadbSlaConfig: MariadbSlaConfig (type)
        if (this.MariadbSlaConfig != null) {
            var fspec = this.MariadbSlaConfig.AsFieldSpec(conf.Child("mariadbSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mariadbSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> MongoConfig? MongoConfig
        // GraphQL -> mongoConfig: MongoConfig (type)
        if (this.MongoConfig != null) {
            var fspec = this.MongoConfig.AsFieldSpec(conf.Child("mongoConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mongoConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> MssqlConfig? MssqlConfig
        // GraphQL -> mssqlConfig: MssqlConfig (type)
        if (this.MssqlConfig != null) {
            var fspec = this.MssqlConfig.AsFieldSpec(conf.Child("mssqlConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mssqlConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> MysqldbSlaConfig? MysqldbSlaConfig
        // GraphQL -> mysqldbSlaConfig: MysqldbSlaConfig (type)
        if (this.MysqldbSlaConfig != null) {
            var fspec = this.MysqldbSlaConfig.AsFieldSpec(conf.Child("mysqldbSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mysqldbSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> NcdSlaConfig? NcdSlaConfig
        // GraphQL -> ncdSlaConfig: NcdSlaConfig (type)
        if (this.NcdSlaConfig != null) {
            var fspec = this.NcdSlaConfig.AsFieldSpec(conf.Child("ncdSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "ncdSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> OracleConfig? OracleConfig
        // GraphQL -> oracleConfig: OracleConfig (type)
        if (this.OracleConfig != null) {
            var fspec = this.OracleConfig.AsFieldSpec(conf.Child("oracleConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "oracleConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> PostgresDbClusterSlaConfig? PostgresDbClusterSlaConfig
        // GraphQL -> postgresDbClusterSlaConfig: PostgresDbClusterSlaConfig (type)
        if (this.PostgresDbClusterSlaConfig != null) {
            var fspec = this.PostgresDbClusterSlaConfig.AsFieldSpec(conf.Child("postgresDbClusterSlaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "postgresDbClusterSlaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> SapHanaConfig? SapHanaConfig
        // GraphQL -> sapHanaConfig: SapHanaConfig (type)
        if (this.SapHanaConfig != null) {
            var fspec = this.SapHanaConfig.AsFieldSpec(conf.Child("sapHanaConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "sapHanaConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> VmwareVmConfig? VmwareVmConfig
        // GraphQL -> vmwareVmConfig: VmwareVmConfig (type)
        if (this.VmwareVmConfig != null) {
            var fspec = this.VmwareVmConfig.AsFieldSpec(conf.Child("vmwareVmConfig"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "vmwareVmConfig" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AwsNativeDynamoDbSlaConfig? AwsNativeDynamoDbSlaConfig
        // GraphQL -> awsNativeDynamoDbSlaConfig: AwsNativeDynamoDbSlaConfig (type)
        if (ec.Includes("awsNativeDynamoDbSlaConfig",false))
        {
            if(this.AwsNativeDynamoDbSlaConfig == null) {

                this.AwsNativeDynamoDbSlaConfig = new AwsNativeDynamoDbSlaConfig();
                this.AwsNativeDynamoDbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsNativeDynamoDbSlaConfig"));

            } else {

                this.AwsNativeDynamoDbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsNativeDynamoDbSlaConfig"));

            }
        }
        else if (this.AwsNativeDynamoDbSlaConfig != null && ec.Excludes("awsNativeDynamoDbSlaConfig",false))
        {
            this.AwsNativeDynamoDbSlaConfig = null;
        }
        //      C# -> AwsNativeS3SlaConfig? AwsNativeS3SlaConfig
        // GraphQL -> awsNativeS3SlaConfig: AwsNativeS3SlaConfig (type)
        if (ec.Includes("awsNativeS3SlaConfig",false))
        {
            if(this.AwsNativeS3SlaConfig == null) {

                this.AwsNativeS3SlaConfig = new AwsNativeS3SlaConfig();
                this.AwsNativeS3SlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsNativeS3SlaConfig"));

            } else {

                this.AwsNativeS3SlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsNativeS3SlaConfig"));

            }
        }
        else if (this.AwsNativeS3SlaConfig != null && ec.Excludes("awsNativeS3SlaConfig",false))
        {
            this.AwsNativeS3SlaConfig = null;
        }
        //      C# -> AwsRdsConfig? AwsRdsConfig
        // GraphQL -> awsRdsConfig: AwsRdsConfig (type)
        if (ec.Includes("awsRdsConfig",false))
        {
            if(this.AwsRdsConfig == null) {

                this.AwsRdsConfig = new AwsRdsConfig();
                this.AwsRdsConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsRdsConfig"));

            } else {

                this.AwsRdsConfig.ApplyExploratoryFieldSpec(ec.NewChild("awsRdsConfig"));

            }
        }
        else if (this.AwsRdsConfig != null && ec.Excludes("awsRdsConfig",false))
        {
            this.AwsRdsConfig = null;
        }
        //      C# -> AzureBlobConfig? AzureBlobConfig
        // GraphQL -> azureBlobConfig: AzureBlobConfig (type)
        if (ec.Includes("azureBlobConfig",false))
        {
            if(this.AzureBlobConfig == null) {

                this.AzureBlobConfig = new AzureBlobConfig();
                this.AzureBlobConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureBlobConfig"));

            } else {

                this.AzureBlobConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureBlobConfig"));

            }
        }
        else if (this.AzureBlobConfig != null && ec.Excludes("azureBlobConfig",false))
        {
            this.AzureBlobConfig = null;
        }
        //      C# -> AzureCosmosNosqlConfig? AzureCosmosNosqlConfig
        // GraphQL -> azureCosmosNosqlConfig: AzureCosmosNosqlConfig (type)
        if (ec.Includes("azureCosmosNosqlConfig",false))
        {
            if(this.AzureCosmosNosqlConfig == null) {

                this.AzureCosmosNosqlConfig = new AzureCosmosNosqlConfig();
                this.AzureCosmosNosqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureCosmosNosqlConfig"));

            } else {

                this.AzureCosmosNosqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureCosmosNosqlConfig"));

            }
        }
        else if (this.AzureCosmosNosqlConfig != null && ec.Excludes("azureCosmosNosqlConfig",false))
        {
            this.AzureCosmosNosqlConfig = null;
        }
        //      C# -> AzurePostgresFlexibleServerConfig? AzurePostgresFlexibleServerConfig
        // GraphQL -> azurePostgresFlexibleServerConfig: AzurePostgresFlexibleServerConfig (type)
        if (ec.Includes("azurePostgresFlexibleServerConfig",false))
        {
            if(this.AzurePostgresFlexibleServerConfig == null) {

                this.AzurePostgresFlexibleServerConfig = new AzurePostgresFlexibleServerConfig();
                this.AzurePostgresFlexibleServerConfig.ApplyExploratoryFieldSpec(ec.NewChild("azurePostgresFlexibleServerConfig"));

            } else {

                this.AzurePostgresFlexibleServerConfig.ApplyExploratoryFieldSpec(ec.NewChild("azurePostgresFlexibleServerConfig"));

            }
        }
        else if (this.AzurePostgresFlexibleServerConfig != null && ec.Excludes("azurePostgresFlexibleServerConfig",false))
        {
            this.AzurePostgresFlexibleServerConfig = null;
        }
        //      C# -> AzureSqlDatabaseDbConfig? AzureSqlDatabaseDbConfig
        // GraphQL -> azureSqlDatabaseDbConfig: AzureSqlDatabaseDbConfig (type)
        if (ec.Includes("azureSqlDatabaseDbConfig",false))
        {
            if(this.AzureSqlDatabaseDbConfig == null) {

                this.AzureSqlDatabaseDbConfig = new AzureSqlDatabaseDbConfig();
                this.AzureSqlDatabaseDbConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureSqlDatabaseDbConfig"));

            } else {

                this.AzureSqlDatabaseDbConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureSqlDatabaseDbConfig"));

            }
        }
        else if (this.AzureSqlDatabaseDbConfig != null && ec.Excludes("azureSqlDatabaseDbConfig",false))
        {
            this.AzureSqlDatabaseDbConfig = null;
        }
        //      C# -> AzureSqlManagedInstanceDbConfig? AzureSqlManagedInstanceDbConfig
        // GraphQL -> azureSqlManagedInstanceDbConfig: AzureSqlManagedInstanceDbConfig (type)
        if (ec.Includes("azureSqlManagedInstanceDbConfig",false))
        {
            if(this.AzureSqlManagedInstanceDbConfig == null) {

                this.AzureSqlManagedInstanceDbConfig = new AzureSqlManagedInstanceDbConfig();
                this.AzureSqlManagedInstanceDbConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureSqlManagedInstanceDbConfig"));

            } else {

                this.AzureSqlManagedInstanceDbConfig.ApplyExploratoryFieldSpec(ec.NewChild("azureSqlManagedInstanceDbConfig"));

            }
        }
        else if (this.AzureSqlManagedInstanceDbConfig != null && ec.Excludes("azureSqlManagedInstanceDbConfig",false))
        {
            this.AzureSqlManagedInstanceDbConfig = null;
        }
        //      C# -> Db2Config? Db2Config
        // GraphQL -> db2Config: Db2Config (type)
        if (ec.Includes("db2Config",false))
        {
            if(this.Db2Config == null) {

                this.Db2Config = new Db2Config();
                this.Db2Config.ApplyExploratoryFieldSpec(ec.NewChild("db2Config"));

            } else {

                this.Db2Config.ApplyExploratoryFieldSpec(ec.NewChild("db2Config"));

            }
        }
        else if (this.Db2Config != null && ec.Excludes("db2Config",false))
        {
            this.Db2Config = null;
        }
        //      C# -> GcpCloudSqlConfig? GcpCloudSqlConfig
        // GraphQL -> gcpCloudSqlConfig: GcpCloudSqlConfig (type)
        if (ec.Includes("gcpCloudSqlConfig",false))
        {
            if(this.GcpCloudSqlConfig == null) {

                this.GcpCloudSqlConfig = new GcpCloudSqlConfig();
                this.GcpCloudSqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("gcpCloudSqlConfig"));

            } else {

                this.GcpCloudSqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("gcpCloudSqlConfig"));

            }
        }
        else if (this.GcpCloudSqlConfig != null && ec.Excludes("gcpCloudSqlConfig",false))
        {
            this.GcpCloudSqlConfig = null;
        }
        //      C# -> GithubSlaConfig? GithubSlaConfig
        // GraphQL -> githubSlaConfig: GithubSlaConfig (type)
        if (ec.Includes("githubSlaConfig",false))
        {
            if(this.GithubSlaConfig == null) {

                this.GithubSlaConfig = new GithubSlaConfig();
                this.GithubSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("githubSlaConfig"));

            } else {

                this.GithubSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("githubSlaConfig"));

            }
        }
        else if (this.GithubSlaConfig != null && ec.Excludes("githubSlaConfig",false))
        {
            this.GithubSlaConfig = null;
        }
        //      C# -> IcebergSlaConfig? IcebergSlaConfig
        // GraphQL -> icebergSlaConfig: IcebergSlaConfig (type)
        if (ec.Includes("icebergSlaConfig",false))
        {
            if(this.IcebergSlaConfig == null) {

                this.IcebergSlaConfig = new IcebergSlaConfig();
                this.IcebergSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("icebergSlaConfig"));

            } else {

                this.IcebergSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("icebergSlaConfig"));

            }
        }
        else if (this.IcebergSlaConfig != null && ec.Excludes("icebergSlaConfig",false))
        {
            this.IcebergSlaConfig = null;
        }
        //      C# -> InformixSlaConfig? InformixSlaConfig
        // GraphQL -> informixSlaConfig: InformixSlaConfig (type)
        if (ec.Includes("informixSlaConfig",false))
        {
            if(this.InformixSlaConfig == null) {

                this.InformixSlaConfig = new InformixSlaConfig();
                this.InformixSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("informixSlaConfig"));

            } else {

                this.InformixSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("informixSlaConfig"));

            }
        }
        else if (this.InformixSlaConfig != null && ec.Excludes("informixSlaConfig",false))
        {
            this.InformixSlaConfig = null;
        }
        //      C# -> IrisdbSlaConfig? IrisdbSlaConfig
        // GraphQL -> irisdbSlaConfig: IrisdbSlaConfig (type)
        if (ec.Includes("irisdbSlaConfig",false))
        {
            if(this.IrisdbSlaConfig == null) {

                this.IrisdbSlaConfig = new IrisdbSlaConfig();
                this.IrisdbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("irisdbSlaConfig"));

            } else {

                this.IrisdbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("irisdbSlaConfig"));

            }
        }
        else if (this.IrisdbSlaConfig != null && ec.Excludes("irisdbSlaConfig",false))
        {
            this.IrisdbSlaConfig = null;
        }
        //      C# -> K8sPostgresDbClusterSlaConfig? K8sPostgresDbClusterSlaConfig
        // GraphQL -> k8sPostgresDbClusterSlaConfig: K8sPostgresDbClusterSlaConfig (type)
        if (ec.Includes("k8sPostgresDbClusterSlaConfig",false))
        {
            if(this.K8sPostgresDbClusterSlaConfig == null) {

                this.K8sPostgresDbClusterSlaConfig = new K8sPostgresDbClusterSlaConfig();
                this.K8sPostgresDbClusterSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("k8sPostgresDbClusterSlaConfig"));

            } else {

                this.K8sPostgresDbClusterSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("k8sPostgresDbClusterSlaConfig"));

            }
        }
        else if (this.K8sPostgresDbClusterSlaConfig != null && ec.Excludes("k8sPostgresDbClusterSlaConfig",false))
        {
            this.K8sPostgresDbClusterSlaConfig = null;
        }
        //      C# -> ManagedVolumeSlaConfig? ManagedVolumeSlaConfig
        // GraphQL -> managedVolumeSlaConfig: ManagedVolumeSlaConfig (type)
        if (ec.Includes("managedVolumeSlaConfig",false))
        {
            if(this.ManagedVolumeSlaConfig == null) {

                this.ManagedVolumeSlaConfig = new ManagedVolumeSlaConfig();
                this.ManagedVolumeSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("managedVolumeSlaConfig"));

            } else {

                this.ManagedVolumeSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("managedVolumeSlaConfig"));

            }
        }
        else if (this.ManagedVolumeSlaConfig != null && ec.Excludes("managedVolumeSlaConfig",false))
        {
            this.ManagedVolumeSlaConfig = null;
        }
        //      C# -> MariadbSlaConfig? MariadbSlaConfig
        // GraphQL -> mariadbSlaConfig: MariadbSlaConfig (type)
        if (ec.Includes("mariadbSlaConfig",false))
        {
            if(this.MariadbSlaConfig == null) {

                this.MariadbSlaConfig = new MariadbSlaConfig();
                this.MariadbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("mariadbSlaConfig"));

            } else {

                this.MariadbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("mariadbSlaConfig"));

            }
        }
        else if (this.MariadbSlaConfig != null && ec.Excludes("mariadbSlaConfig",false))
        {
            this.MariadbSlaConfig = null;
        }
        //      C# -> MongoConfig? MongoConfig
        // GraphQL -> mongoConfig: MongoConfig (type)
        if (ec.Includes("mongoConfig",false))
        {
            if(this.MongoConfig == null) {

                this.MongoConfig = new MongoConfig();
                this.MongoConfig.ApplyExploratoryFieldSpec(ec.NewChild("mongoConfig"));

            } else {

                this.MongoConfig.ApplyExploratoryFieldSpec(ec.NewChild("mongoConfig"));

            }
        }
        else if (this.MongoConfig != null && ec.Excludes("mongoConfig",false))
        {
            this.MongoConfig = null;
        }
        //      C# -> MssqlConfig? MssqlConfig
        // GraphQL -> mssqlConfig: MssqlConfig (type)
        if (ec.Includes("mssqlConfig",false))
        {
            if(this.MssqlConfig == null) {

                this.MssqlConfig = new MssqlConfig();
                this.MssqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("mssqlConfig"));

            } else {

                this.MssqlConfig.ApplyExploratoryFieldSpec(ec.NewChild("mssqlConfig"));

            }
        }
        else if (this.MssqlConfig != null && ec.Excludes("mssqlConfig",false))
        {
            this.MssqlConfig = null;
        }
        //      C# -> MysqldbSlaConfig? MysqldbSlaConfig
        // GraphQL -> mysqldbSlaConfig: MysqldbSlaConfig (type)
        if (ec.Includes("mysqldbSlaConfig",false))
        {
            if(this.MysqldbSlaConfig == null) {

                this.MysqldbSlaConfig = new MysqldbSlaConfig();
                this.MysqldbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("mysqldbSlaConfig"));

            } else {

                this.MysqldbSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("mysqldbSlaConfig"));

            }
        }
        else if (this.MysqldbSlaConfig != null && ec.Excludes("mysqldbSlaConfig",false))
        {
            this.MysqldbSlaConfig = null;
        }
        //      C# -> NcdSlaConfig? NcdSlaConfig
        // GraphQL -> ncdSlaConfig: NcdSlaConfig (type)
        if (ec.Includes("ncdSlaConfig",false))
        {
            if(this.NcdSlaConfig == null) {

                this.NcdSlaConfig = new NcdSlaConfig();
                this.NcdSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("ncdSlaConfig"));

            } else {

                this.NcdSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("ncdSlaConfig"));

            }
        }
        else if (this.NcdSlaConfig != null && ec.Excludes("ncdSlaConfig",false))
        {
            this.NcdSlaConfig = null;
        }
        //      C# -> OracleConfig? OracleConfig
        // GraphQL -> oracleConfig: OracleConfig (type)
        if (ec.Includes("oracleConfig",false))
        {
            if(this.OracleConfig == null) {

                this.OracleConfig = new OracleConfig();
                this.OracleConfig.ApplyExploratoryFieldSpec(ec.NewChild("oracleConfig"));

            } else {

                this.OracleConfig.ApplyExploratoryFieldSpec(ec.NewChild("oracleConfig"));

            }
        }
        else if (this.OracleConfig != null && ec.Excludes("oracleConfig",false))
        {
            this.OracleConfig = null;
        }
        //      C# -> PostgresDbClusterSlaConfig? PostgresDbClusterSlaConfig
        // GraphQL -> postgresDbClusterSlaConfig: PostgresDbClusterSlaConfig (type)
        if (ec.Includes("postgresDbClusterSlaConfig",false))
        {
            if(this.PostgresDbClusterSlaConfig == null) {

                this.PostgresDbClusterSlaConfig = new PostgresDbClusterSlaConfig();
                this.PostgresDbClusterSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("postgresDbClusterSlaConfig"));

            } else {

                this.PostgresDbClusterSlaConfig.ApplyExploratoryFieldSpec(ec.NewChild("postgresDbClusterSlaConfig"));

            }
        }
        else if (this.PostgresDbClusterSlaConfig != null && ec.Excludes("postgresDbClusterSlaConfig",false))
        {
            this.PostgresDbClusterSlaConfig = null;
        }
        //      C# -> SapHanaConfig? SapHanaConfig
        // GraphQL -> sapHanaConfig: SapHanaConfig (type)
        if (ec.Includes("sapHanaConfig",false))
        {
            if(this.SapHanaConfig == null) {

                this.SapHanaConfig = new SapHanaConfig();
                this.SapHanaConfig.ApplyExploratoryFieldSpec(ec.NewChild("sapHanaConfig"));

            } else {

                this.SapHanaConfig.ApplyExploratoryFieldSpec(ec.NewChild("sapHanaConfig"));

            }
        }
        else if (this.SapHanaConfig != null && ec.Excludes("sapHanaConfig",false))
        {
            this.SapHanaConfig = null;
        }
        //      C# -> VmwareVmConfig? VmwareVmConfig
        // GraphQL -> vmwareVmConfig: VmwareVmConfig (type)
        if (ec.Includes("vmwareVmConfig",false))
        {
            if(this.VmwareVmConfig == null) {

                this.VmwareVmConfig = new VmwareVmConfig();
                this.VmwareVmConfig.ApplyExploratoryFieldSpec(ec.NewChild("vmwareVmConfig"));

            } else {

                this.VmwareVmConfig.ApplyExploratoryFieldSpec(ec.NewChild("vmwareVmConfig"));

            }
        }
        else if (this.VmwareVmConfig != null && ec.Excludes("vmwareVmConfig",false))
        {
            this.VmwareVmConfig = null;
        }
    }


    #endregion

    } // class ObjectSpecificConfigs
    
    #endregion

    public static class ListObjectSpecificConfigsExtensions
    {
        // This SDK uses the convention of defining field specs as
        // the collection of properties that are not null in an object.
        // When creating a field spec for an object, we look at whether
        // the object is a list or not, and whether it implements an interface
        // or not. The following are the possible combinations:
        // S or L: single object or list object
        // SD or II: self-defined or interface-implementing
        // | S/L | SD/II | How fied spec is created
        // |-----|-------|-------------------------
        // | S   | SD    | all properties (including nested objects) that are not null are included in the field spec.
        // | L   | SD    | the field spec of the first item in the list is used. Other items are ignored.
        // | S   | II    | same as S-SD if object is not composite. If object is composite, the field spec of each item in the composition is included as an inline fragment (... on)
        // | L   | II    | the field spec of each item in the list is included as an inline fragment (... on)
        //
        // Note that L-II means that each item in the list is II (not the list itself).
        // This function handles L-SD and L-II cases.
        public static string AsFieldSpec(
            this List<ObjectSpecificConfigs> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ObjectSpecificConfigs> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ObjectSpecificConfigs> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ObjectSpecificConfigs());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ObjectSpecificConfigs> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types