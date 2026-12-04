# New-RscQueryAccount
## Subcommands
### currentuser
Currently logged-in user.

- The currentuser subcommand takes no arguments.
- Returns User.
### currentuserlogincontext
Current user login context.

- The currentuserlogincontext subcommand takes no arguments.
- Returns UserLoginContext.
### enabledfeatures
Provides a list of all features enabled for the Rubrik account.

- The enabledfeatures subcommand takes no arguments.
- Returns AllEnabledFeaturesForAccountReply.
### id
Deprecated. Returns the caller's RSC account ID.

- The id subcommand takes no arguments.
- Returns System.String.
### lookup
Retrieve account information.

- There is a single argument of type LookupAccountInput.
- Returns LookupAccountReply.
### owners
List of account owners.

- The owners subcommand takes no arguments.
- Returns list of Users.
### products
Retrieves account products that match the specified filters.

- There are 5 arguments.
    - nameFilter - list of ProductNames: Name of product (Data Protection, Ransomware Investigation, etc.).
    - typeFilter - list of ProductTypes: Type of product (Revenue, POC, etc.).
    - stateFilter - list of ProductStates: State of product (Active, Expired, etc.).
    - startDateArg - DateTime: Start date of product (yyyy-mm-dd).
    - endDateArg - DateTime: End date of product (yyyy-mm-dd).
- Returns list of AccountProducts.
### resourcedependencygraph
Get the dependency graph of every entitled config and workload resource
in an AWS account and region, grouped by resource type.

- There is a single argument of type GetAccountResourceDependencyGraphRequest.
- Returns GetAccountResourceDependencyGraphResponse.
### settings
This endpoint is deprecated.

- The settings subcommand takes no arguments.
- Returns AccountSetting.
### users
All the users on the current account.

- There are 4 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: Returns the elements in the list that occur after the specified cursor.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: Returns the elements in the list that occur before the specified cursor.
- Returns list of Users.
