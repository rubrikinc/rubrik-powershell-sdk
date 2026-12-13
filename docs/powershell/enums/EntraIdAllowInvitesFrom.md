### EntraIdAllowInvitesFrom
These values specify who can invite guest users to the tenant.

- ENTRA_ID_ALLOW_INVITES_FROM_UNSPECIFIED - It is not known who can invite guests to the tenant.
- ENTRA_ID_ALLOW_INVITES_FROM_EVERYONE - Anyone in the tenant can invite guests, including guests and users without administrator roles.
- ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_GUEST_INVITERS_AND_ALL_MEMBERS - Members and users in designated roles can invite guests, as can guests with member permissions.
- ENTRA_ID_ALLOW_INVITES_FROM_ADMINS_AND_GUEST_INVITERS - Only users in designated administrator or guest inviter roles can invite guests.
- ENTRA_ID_ALLOW_INVITES_FROM_NONE - No one in the tenant can invite guests, including administrators.
