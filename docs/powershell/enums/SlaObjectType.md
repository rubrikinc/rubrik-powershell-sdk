### SlaObjectType
Type of objects managed by SLA Domains.

- UNKNOWN_OBJECT_TYPE - Unknown object.
- SAP_HANA_OBJECT_TYPE - SAP HANA object.
- AWS_EC2_EBS_OBJECT_TYPE - AWS EC2 EBS object.
- AWS_RDS_OBJECT_TYPE - AWS RDS object.
- AZURE_OBJECT_TYPE - Azure object.
- GCP_OBJECT_TYPE - GCP object.
- O365_OBJECT_TYPE - Office 365 object.
- VSPHERE_OBJECT_TYPE - VSphere object.
- KUPR_OBJECT_TYPE - Kubernetes object.
- FILESET_OBJECT_TYPE - Fileset object.
- CASSANDRA_OBJECT_TYPE - Cassandra object.
- VOLUME_GROUP_OBJECT_TYPE - Volume group object.
- MSSQL_OBJECT_TYPE - MSSQL object.
- AZURE_SQL_DATABASE_OBJECT_TYPE - Azure SQL Database object.
- AZURE_SQL_MANAGED_INSTANCE_OBJECT_TYPE - Azure SQL Managed Instance object.
- SNAPMIRROR_CLOUD_OBJECT_TYPE - SnapMirror Cloud object.
- DB2_OBJECT_TYPE - Db2.
- MONGODB_OBJECT_TYPE - MongoDB object.
- MANAGED_VOLUME_OBJECT_TYPE - Managed Volume object.
- EXCHANGE_OBJECT_TYPE - Microsoft Exchange.
- HYPERV_OBJECT_TYPE - HyperV SLA Domain object.
- NUTANIX_OBJECT_TYPE - Nutanix object.
- NAS_OBJECT_TYPE - NAS object.
- ORACLE_OBJECT_TYPE - Oracle object.
- VCD_OBJECT_TYPE - VCD vApp object.
- MONGO_OBJECT_TYPE - CDM Mongo object.
- AZURE_AD_OBJECT_TYPE - Azure Active Directory object.
- AZURE_BLOB_OBJECT_TYPE - Azure Blob object.
- AWS_S3_OBJECT_TYPE - AWS S3 object.
- ACTIVE_DIRECTORY_OBJECT_TYPE - Active Directory object.
- K8S_OBJECT_TYPE - CDM Native K8s object.
- ATLASSIAN_JIRA_OBJECT_TYPE - Atlassian Jira object.
- POSTGRES_DB_CLUSTER_OBJECT_TYPE - PostgreSQL DB Cluster object.
- SALESFORCE_OBJECT_TYPE - Salesforce object.
- M365_BACKUP_STORAGE_OBJECT_TYPE - Microsoft 365 Backup Storage object.
- MYSQLDB_OBJECT_TYPE - MySQL object.
- D365_OBJECT_TYPE - D365 Object.
- NCD_OBJECT_TYPE - NAS Cloud Direct object.
- AWS_DYNAMODB_OBJECT_TYPE - AWS DynamoDB object.
- OPENSTACK_OBJECT_TYPE - OpenStack object.
- GOOGLE_WORKSPACE_OBJECT_TYPE - Google Workspace object.
- INFORMIX_INSTANCE_OBJECT_TYPE - Informix object.
- AZURE_DEVOPS_OBJECT_TYPE - Azure DevOps object.
- OLVM_OBJECT_TYPE - OLVM object.
- OKTA_OBJECT_TYPE - Okta object.
- GCP_CLOUD_SQL_OBJECT_TYPE - GCP Cloud SQL object.
- PROXMOX_OBJECT_TYPE - Proxmox object.
- GITHUB_OBJECT_TYPE - GitHub object.
- AWS_CONFIG_OBJECT_TYPE - AWS Config object.
- FUSION_COMPUTE_OBJECT_TYPE - FusionCompute object.
- GCP_ALLOY_DB_CLUSTER_OBJECT_TYPE - GCP AlloyDB Cluster object.
- PURE_STORAGE_OBJECT_TYPE - Pure Storage object.
- GCP_BIGQUERY_OBJECT_TYPE - GCP BigQuery object.
- AZURE_POSTGRES_FLEXIBLE_SERVER_OBJECT_TYPE - Azure PostgreSQL Flexible Server object.
- GLUE_ICEBERG_TABLE_OBJECT_TYPE - Glue Iceberg Table object.
- RSC_TAG_OBJECT_TYPE - RSC tag object. Used when an SLA Domain is assigned to an RSC tag so
that assigned objects inherit the SLA Domain from the tag.
- PING_FEDERATE_OBJECT_TYPE - Ping Federate object.
- POWER_PLATFORM_OBJECT_TYPE - Power Platform SLA object type. Covers the environment plus all
Power Platform objects (canvas app, model-driven app, flow).
- S3_TABLES_ICEBERG_TABLE_OBJECT_TYPE - S3 Tables Iceberg Table object.
- MARIADB_OBJECT_TYPE - MariaDB object.
- ANTHROPIC_OBJECT_TYPE - Anthropic object.
- IRISDB_INSTANCE_OBJECT_TYPE - IRIS DB instance object type. SLA Domains are assigned at the instance
level; databases within the instance inherit the instance's SLA Domain.
- HPE_VME_OBJECT_TYPE - HPE Virtual Machine Essentials SLA Domain object.
- AZURE_COSMOS_NOSQL_OBJECT_TYPE - Azure Cosmos DB for NoSQL object. SLA Domains are assignable at the
account, database and container levels; the container is the object
that is backed up, and the levels above it cascade their SLA Domain
down to the containers beneath them.
- K8S_POSTGRES_DB_CLUSTER_OBJECT_TYPE - K8s PostgreSQL database cluster object type. SLA Domains are assigned at
the cluster level; databases within the cluster inherit the cluster's
SLA Domain.
- M365_CONFIGS_OBJECT_TYPE - Microsoft 365 Configs Object.
- GCP_GCS_BUCKET_OBJECT_TYPE - GCP Cloud Storage bucket object. SLA Domains are assignable at the
project and bucket levels; the bucket is the object that is backed up.
- SANGFOR_OBJECT_TYPE - Sangfor Cloud Platform SLA Domain object.
- GCP_SPANNER_OBJECT_TYPE - GCP Spanner object. SLA Domains are assignable at the instance and
database levels; the database is the object that is backed up, and an
instance-level SLA Domain cascades to the databases beneath it.
- ENTRA_CONNECT_OBJECT_TYPE - Entra Connect server object. SLA Domains are assigned directly to the
server; it is its own SLA hierarchy root.
