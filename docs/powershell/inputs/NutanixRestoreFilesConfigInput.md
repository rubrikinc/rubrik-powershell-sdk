### NutanixRestoreFilesConfigInput
Supported in v5.0+

- restoreConfig: list of NutanixRestoreFileConfigInputs
  - Required. Supported in v5.0+
Directory of folder to copy files into.
- targetVirtualMachineId: System.String
  - Supported in v9.0+
Workload ID of the target AHV virtual machine, which is the destination for the recovered data.
- guestCredentialId: System.String
  - Supported in v9.7
ID of a stored guest OS credential for Nutanix Guest Tools to sign in with. When this ID is specified, the 'guestUsername', 'guestPassword', and 'shouldSaveCredentials' fields are ignored. Applies only when 'shouldUseNgtPath' is 'true'.
- ignoreErrors: System.Boolean
  - Supported in v9.5+
Whether to ignore errors during restore jobs that use the Rubrik Backup Service. When 'true', errors are ignored. The default value is 'false' and errors are not ignored.
- guestUsername: System.String
  - Supported in v9.7
Guest OS user name for Nutanix Guest Tools to sign in with. Include the domain in this value when the account is domain-qualified. Applies only when 'shouldUseNgtPath' is 'true'.
- shouldUseNgtPath: System.Boolean
  - Supported in v9.7
Whether to recover the files through Nutanix Guest Tools instead of the Rubrik Backup Service. When 'true', the recovery does not need an agent inside the guest or network access to it. The default value is 'false' and the Rubrik Backup Service is used.
- shouldSaveCredentials: System.Boolean
  - Supported in v9.7
Whether to save the guest OS credential given in 'guestUsername' and 'guestPassword' for future recoveries. When 'true', the credential is saved when the recovery starts, before any file is transferred, so a later failure does not require entering it again. A saved credential that does not work can be updated or deleted afterwards. The default value is 'false'. Applies only when 'shouldUseNgtPath' is 'true'.
- guestPassword: System.String
  - Supported in v9.7
Password for 'guestUsername'. Applies only when 'shouldUseNgtPath' is 'true'.
- guestDescription: System.String
  - Supported in v9.7
Optional label for the guest OS credential saved in 'guestUsername'. Applies only when 'shouldUseNgtPath' is 'true' and 'shouldSaveCredentials' is 'true'.
