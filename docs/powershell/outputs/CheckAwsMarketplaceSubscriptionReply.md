### CheckAwsMarketplaceSubscriptionReply
Response for AWS marketplace subscription check.

- isSubscribed: System.Boolean
  - Whether the user is subscribed to the marketplace product.
- productCode: System.String
  - AWS marketplace product code.
- message: System.String
  - Additional message with details.
- marketplaceTermsLink: System.String
  - AWS marketplace terms link for subscription.
- isVerificationInconclusive: System.Boolean
  - True when the subscription could not be verified for a reason the caller
cannot act on (permissions, missing instances, AWS errors). is_subscribed
is false in this case and callers must not block on it.
