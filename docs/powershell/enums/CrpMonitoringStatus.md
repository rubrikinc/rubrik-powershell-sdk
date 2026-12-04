### CrpMonitoringStatus
Infrastructure Monitoring status of a Critical Resource Protection workload:
whether its deletion is alerted on, and, when the customer opted it in but it
is not, the first requirement it misses, in the order the customer fixes them.

- MONITORED - Opted in, and every requirement for an alert holds.
- UNMONITORED - Not opted in.
- SETUP_NEEDED_ACCOUNT_NOT_CONNECTED - Opted in, but the AWS account has no Infrastructure Alerts feature in a
working state.
- SETUP_NEEDED_REGION_NOT_ADDED - Opted in, but the workload's region is not selected for Infrastructure
Alerts on its account.
- SETUP_NEEDED_CLOUDTRAIL_NOT_CONNECTED - Opted in and the region is selected, but deletions from that region do
not reach RSC.
- SETUP_NEEDED_SLA_DOMAIN_NOT_ASSIGNED - Opted in and connected, but the workload has no SLA Domain.
