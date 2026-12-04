### K8sVmSnapshotSummary
Supported in v9.3+
Properties of the Kubernetes virtual machine snapshot.

- name: System.String
  - Required. Supported in v9.3+
Name of the Kubernetes Virtual Machine.
- k8SClusterUuid: System.String
  - UUID of the Kubernetes cluster of the virtual machine the snapshot belongs to.
- vmNamespaceName: System.String
  - Name of the Kubernetes namespace of the virtual machine the snapshot belongs to.
- baseSnapshotSummary: BaseSnapshotSummary
  - The base snapshot summary for Kubernetes virtual machine snapshot.
- vmId: System.String
  - Managed ID of the Kubernetes virtual machine the snapshot belongs to.
- metadata: System.String
  - Required. Supported in v9.3+
Metadata of the Kubernetes Virtual Machine Snapshot, which includes volume information and virtual machine disk names.
- isVmArchived: System.Boolean
  - Whether the Kubernetes virtual machine the snapshot belongs to has been deleted.
