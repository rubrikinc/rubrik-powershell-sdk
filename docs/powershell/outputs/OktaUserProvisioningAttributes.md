### OktaUserProvisioningAttributes
USER_PROVISIONING (To App) settings captured for the application. Each field
reflects an on/off provisioning toggle or setting as of the backup.

- createUsers: OktaProvisioningToggleStatus
  - Whether Okta creates user accounts in the app.
- updateUserAttributes: OktaProvisioningToggleStatus
  - Whether Okta updates app user attributes from the Okta profile.
- deactivateUsers: OktaProvisioningToggleStatus
  - Whether Okta deactivates user accounts in the app.
- syncPassword: OktaProvisioningToggleStatus
  - Whether Okta pushes/syncs passwords to the app.
- passwordSeed: OktaProvisioningPasswordSeed
  - How the app password is seeded. Applies only when password sync is on.
- passwordChange: OktaProvisioningPasswordChange
  - Whether a password change syncs to the app. Applies only when password sync
is on.
