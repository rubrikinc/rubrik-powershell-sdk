### K8sClusterSummary
Supported in v9.0+
Key properties of a Kubernetes cluster.

- id: System.String
  - Required. Supported in v9.0+
ID of the Kubernetes cluster.
- backupSubnetCidr: System.String
  - Supported in v9.6+
Comma-separated IPv4 CIDR(s) the per-node backup proxy binds its backup NIC within. Populated only when dataPathTransport is pernodeproxy.
- name: System.String
  - Required. Supported in v9.0+
Name of the Kubernetes cluster.
- port: System.Int32
  - Supported in v9.6+
NodePort or LoadBalancer port used to reach the kupr proxy service.
- kuprServerProxyPodMultusIp: System.String
  - Supported in v9.6+
IP address of the kupr proxy pod on the Multus secondary network. Populated only for Multus transport clusters.
- crdServiceAccountInfo: ServiceAccountInfo
  - Supported in v9.2+
The details of the RSC service account used for CRD operations.
- registry: System.String
  - Supported in v9.0+
Container registry URL for storing Rubrik container images.
- effectiveSlaType: System.String
  - Supported in v9.6+
Type of the effective SLA domain.
- numLabels: System.Int32
  - Supported in v9.6+
Number of K8s labels tracked by CDM for this cluster. Null on list responses.
- distribution: System.String
  - Supported in v9.1+
Distribution of the Kubernetes cluster.
- helmStatus: System.String
  - Supported in v9.6+
Helm chart status for manifest-onboarded clusters (e.g. synced, stale).
- kuprServerProxyConfig: KuprServerProxyConfig
  - Supported in v9.2+
The configuration for the kupr server proxy being used.
- nadName: System.String
  - Supported in v9.6+
Network Attachment Definition name for Multus transport clusters.
- maxPvcsPerAgent: System.Int32
  - Supported in v9.6+
Maximum number of PVCs assigned to a single kupr backup agent. Omitted when FF is off.
- transport: System.String
  - Supported in v9.1+
The transport type used for communication with the Kubernetes cluster.
- nadNamespace: System.String
  - Supported in v9.6+
Namespace of the Network Attachment Definition for Multus transport clusters.
- workloads: list of K8sWorkloadComponentSummarys
  - Supported in v9.6+
In-cluster Rubrik workload components (persistent and on-demand). Null on list responses; populated only by the single-cluster GET.
- maxConcurrentAgents: System.Int32
  - Supported in v9.6+
Maximum number of kupr backup agents allowed to run concurrently. Omitted when FF is off.
- slaProtection: SlaProtection
  - How the Kubernetes cluster is protected, computed by the Rubrik cluster. Use this, not effectiveSlaId, to display the protection of the cluster.
- dataPathTransport: System.String
  - Supported in v9.6+
Transport type used for RBA data movers. Set to pernodeproxy when the per-node backup proxy DaemonSet routes data traffic. Null for clusters without per-node-proxy configured.
- effectiveSlaSource: System.String
  - Supported in v9.6+
Source of the effective SLA (direct assignment or inherited hierarchy).
- kubevirtVersion: System.String
  - Supported in v9.6+
KubeVirt version installed on the cluster, or null if KubeVirt is not present. Populated by the cluster refresh task.
- loadbalancerIpDns: System.String
  - Supported in v9.6+
LoadBalancer IP or DNS name for the kupr proxy service. Populated only for LoadBalancer transport clusters.
- onboardingServiceAccountInfo: ServiceAccountInfo
  - Supported in v9.2+
The details of the RSC service account used for onboarding using manifest.
- helmVersion: System.String
  - Supported in v9.6+
Helm chart version deployed on the cluster.
- lastRefreshTime: DateTime
  - Supported in v9.0+
Last refresh time of the Kubernetes cluster.
- namespaceCount: System.Int32
  - Supported in v9.6+
Number of Kubernetes namespaces discovered in this cluster.
- numProtectionSets: System.Int32
  - Supported in v9.6+
Number of CDM protection sets defined for this cluster. Null on list responses.
- region: System.String
  - Supported in v9.1+
Region of the Kubernetes cluster.
- discoveryScope: K8sDiscoveryScope
  - Limits discovery and protection for this CDM to a subset of namespaces and/or label selectors.
- effectiveSlaId: System.String
  - Supported in v9.6+
Effective SLA domain ID inherited or directly assigned.
- onboardingType: System.String
  - Supported in v9.2+
The type of onboarding. It can be kubeconfig or manifest.
- pvcGroupingStrategy: System.String
  - Supported in v9.6+
PVC grouping strategy (node_affinity | count). Omitted when FF is off.
- status: System.String
  - Required. Supported in v9.0+
Connection status of the Kubernetes cluster.
- k8SVersion: System.String
  - Supported in v9.6+
Kubernetes server version reported by the cluster API.
- numVms: System.Int32
  - Supported in v9.6+
Number of KubeVirt VMs discovered in this cluster. Null on list responses.
