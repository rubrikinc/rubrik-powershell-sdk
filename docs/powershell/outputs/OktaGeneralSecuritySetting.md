### OktaGeneralSecuritySetting
An org-wide Okta security setting. Okta keeps exactly one of each type per
org, so the setting has no Okta ID of its own.

- id: System.String
  - Stable ID of the setting, derived from setting_type with one ID per type,
such as "threat_insight". It is the same in every tenant and snapshot. Use
it wherever an Okta object ID is expected, such as recovery input and
dependent object filters.
- settingType: OktaGeneralSecuritySettingType
  - The kind of setting.
- displayName: System.String
  - The setting's English display name, used where Okta objects of every type
are listed together, such as dependent objects. A client that shows the
setting on its own should label it from setting_type, since this name is
not localized.
- detail: OktaGeneralSecuritySettingDetailUnion
  - The setting's type-specific configuration.
