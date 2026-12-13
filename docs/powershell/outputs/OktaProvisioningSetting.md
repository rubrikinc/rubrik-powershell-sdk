### OktaProvisioningSetting
A single backed-up provisioning setting (one feature) for an application.

- userProvisioning: OktaUserProvisioningAttributes
  - USER_PROVISIONING (To App) attributes. Set only if the app has the
USER_PROVISIONING feature.
- inboundProvisioning: OktaInboundProvisioningAttributes
  - INBOUND_PROVISIONING (To Okta) attributes. Set only if the app has the
INBOUND_PROVISIONING feature.
