### AccountResourceGraphNode
AccountResourceGraphNode is one resource in the account-wide dependency
graph. The resource type is hoisted to the enclosing AccountResourceGroup
to save payload space.

- autoId: System.String
  - Response-local numeric ID of the resource. Config resources use their
stored auto ID; workloads receive sequential IDs after the largest config
auto ID. Not stable across calls; use uri to reference a resource.
- uri: System.String
  - The resource's AWS ARN. Pass it unchanged in an application's resource
inclusion or exclusion list. A launch template version has no ARN of its
own, so its uri is the template ARN with the version appended after a
colon.
- name: System.String
  - Display name of the resource.
- isTagged: System.Boolean
  - True only when the resource is of an anchor type and matches at least
one of the requested tag filters (OR across filters). Only such a
resource starts an application in sync through its tags; a matching
resource of any other type is reported as not tagged.
- relatedResourceIds: list of System.Strings
  - Auto IDs of the resources this resource is connected to.
- gatedRelatedResourceIds: list of System.Strings
  - Subset of relatedResourceIds that application sync follows from this
resource only while the resource named by gate_resource_id starts the
application. Empty when the node has no gate.
- gateResourceId: System.String
  - Auto ID of the resource that opens this node's gate. Application sync
follows gated_resource_ids only while that resource starts the
application: it is an anchor-type resource matching the application tags,
or it is in the resource inclusion list. 0 means the node has no gate.
Only an AWS subnet has a gate, granted by its VPC.
