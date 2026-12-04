// New-RscQueryCertificate.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Management.Automation;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using GraphQL;
using RubrikSecurityCloud;
using RubrikSecurityCloud.Types;
using RubrikSecurityCloud.NetSDK.Client;
using RubrikSecurityCloud.PowerShell.Private;

// ignore warning 'Missing XML comment'
#pragma warning disable 1591

namespace RubrikSecurityCloud.PowerShell.Cmdlets
{
    /// <summary>
    /// Create a new RscQuery object for any of the 14
    /// operations in the 'Certificates' API domain:
    /// AssignableGlobalCertificates, AuthoritySettings, Certificates, CertificatesWithKey, ClusterCertificates, ClusterCsr, ClusterWebSigned, GlobalCertificate, GlobalCertificates, Info, RunRotationPrechecks, SigningRequest, SigningRequests, or Validate.
    /// </summary>
    /// <description>
    /// New-RscQueryCertificate creates a new
    /// query object for operations
    /// in the 'Certificates' API domain. It only creates a data structure,
    /// it does not execute the operation. This cmdlet does not need a
    /// connection to run. To execute the operation, either call Invoke()
    /// on the object returned by this cmdlet, or pass the object to
    /// Invoke-Rsc.
    /// There are 14 operations
    /// in the 'Certificates' API domain. Select the operation this
    /// query is for by specifying the appropriate value for the
    /// -Operation parameter;
    /// one of: AssignableGlobalCertificates, AuthoritySettings, Certificates, CertificatesWithKey, ClusterCertificates, ClusterCsr, ClusterWebSigned, GlobalCertificate, GlobalCertificates, Info, RunRotationPrechecks, SigningRequest, SigningRequests, or Validate.
    /// Each operation has its own set of variables that can be set with
    /// the -Var parameter. For more info about the variables, 
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryCertificate -AssignableGlobalCertificates).Info().
    /// Each operation also has its own set of fields that can be
    /// selected for retrieval. If you do not specify any fields,
    /// a set of default fields will be selected. The selection is
    /// rule-based, and tries to select the most commonly used fields.
    /// For example if a field is named 'id' or 'name', 
    /// it will be selected. If you give -FieldProfile DETAIL, then
    /// another set of rules will be used to select more fields on top
    /// of the default fields. The set of rules for selecting fields
    /// is called a field profile. You can specify a field profile
    /// with the -FieldProfile parameter. You can add or remove fields
    /// from the field profile with the -AddField and -RemoveField
    /// parameters. If you end up with too many -AddField and -RemoveField
    /// parameters, you can list them in a text file, one per line,
    /// with a '+' or '-' prefix, and pass the file name to the
    /// -FilePatch parameter. Profiles and Patches are one way to
    /// customize the fields that are selected. Another way is to
    /// specify the fields by passing the -Field parameter an object
    /// that contains the fields you want to select as properties.
    /// Any property that is not null in that object is interpreted
    /// as a field to select
    /// (and the actual values they are set to do not matter).
    /// The [RubrikSecurityCloud.Types] namespace
    /// contains a set of classes that you can use to specify fields.
    /// To know what [RubrikSecurityCloud.Types] object to use
    /// for a specific operation,
    /// call Info() on the object returned by this cmdlet, for example:
    /// (New-RscQueryCertificate -AssignableGlobalCertificates).Info().
    /// You can combine a -Field parameter with patching parameters.
    /// -Field is applied first, then -FilePatch, -AddField and -RemoveField.
    ///
    /// </description>
    ///
    /// <example>
    /// Runs the AssignableGlobalCertificates operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: AssignableGlobalCertificates
    /// 
    /// $query = New-RscQueryCertificate -Operation AssignableGlobalCertificates
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someGlobalCertificateSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateSortBy]) for enum values.
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	searchText = $someString
    /// 	# OPTIONAL
    /// 	hasKey = $someBoolean
    /// 	# OPTIONAL
    /// 	statuses = @(
    /// 		$someGlobalCertificateStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateStatus]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	clusterIds = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	isTrustedAny = $someBoolean
    /// 	# OPTIONAL
    /// 	isRscBorn = $someBoolean
    /// 	# OPTIONAL
    /// 	isCa = $someBoolean
    /// 	# OPTIONAL
    /// 	issuerTypes = @(
    /// 		$someIssuerType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.IssuerType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	renewalStatuses = @(
    /// 		$someCertificateRotationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateRotationStatus]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	cdmUsages = @(
    /// 		$someCdmCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmCertificateUsage]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	isRubrikManaged = $someBoolean
    /// 	# OPTIONAL
    /// 	rscUsages = @(
    /// 		$someCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsage]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	usageLocations = @(
    /// 		$someCertificateUsageLocation # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsageLocation]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	keyTypes = @(
    /// 		$someKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.KeyType]) for enum values.
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GlobalCertificateConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the AuthoritySettings operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: AuthoritySettings
    /// 
    /// $query = New-RscQueryCertificate -Operation AuthoritySettings
    /// 
    /// # No variables for this query.
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CertificateAuthoritySettingsReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Certificates operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: Certificates
    /// 
    /// $query = New-RscQueryCertificate -Operation Certificates
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someCertMgmtSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertMgmtSortBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.searchTerm = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CertificateConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the CertificatesWithKey operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: CertificatesWithKey
    /// 
    /// $query = New-RscQueryCertificate -Operation CertificatesWithKey
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CertificateConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterCertificates operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: ClusterCertificates
    /// 
    /// $query = New-RscQueryCertificate -Operation ClusterCertificates
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	clusterUuid = $someString
    /// 	# OPTIONAL
    /// 	description = $someString
    /// 	# OPTIONAL
    /// 	expiration = $someString
    /// 	# OPTIONAL
    /// 	hasKey = $someBoolean
    /// 	# OPTIONAL
    /// 	includeExpired = $someBoolean
    /// 	# OPTIONAL
    /// 	isTrusted = $someBoolean
    /// 	# OPTIONAL
    /// 	name = $someString
    /// 	# OPTIONAL
    /// 	sortBy = $someV1QueryCertificatesRequestSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryCertificatesRequestSortBy]) for enum values.
    /// 	# OPTIONAL
    /// 	sortOrder = $someV1QueryCertificatesRequestSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryCertificatesRequestSortOrder]) for enum values.
    /// 	# OPTIONAL
    /// 	excludeUsages = @(
    /// 		$someExcludeUsages # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ExcludeUsages]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	isInternal = $someBoolean
    /// 	# OPTIONAL
    /// 	pemFile = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CertificateSummaryListResponse
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterCsr operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: ClusterCsr
    /// 
    /// $query = New-RscQueryCertificate -Operation ClusterCsr
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ClusterCsr
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the ClusterWebSigned operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: ClusterWebSigned
    /// 
    /// $query = New-RscQueryCertificate -Operation ClusterWebSigned
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	id = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ClusterWebSignedCertificateReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GlobalCertificate operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: GlobalCertificate
    /// 
    /// $query = New-RscQueryCertificate -Operation GlobalCertificate
    /// 
    /// # REQUIRED
    /// $query.Var.certificateId = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GlobalCertificate
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the GlobalCertificates operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: GlobalCertificates
    /// 
    /// $query = New-RscQueryCertificate -Operation GlobalCertificates
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someGlobalCertificateSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateSortBy]) for enum values.
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	searchText = $someString
    /// 	# OPTIONAL
    /// 	hasKey = $someBoolean
    /// 	# OPTIONAL
    /// 	statuses = @(
    /// 		$someGlobalCertificateStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateStatus]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	clusterIds = @(
    /// 		$someString
    /// 	)
    /// 	# OPTIONAL
    /// 	isTrustedAny = $someBoolean
    /// 	# OPTIONAL
    /// 	isRscBorn = $someBoolean
    /// 	# OPTIONAL
    /// 	isCa = $someBoolean
    /// 	# OPTIONAL
    /// 	issuerTypes = @(
    /// 		$someIssuerType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.IssuerType]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	renewalStatuses = @(
    /// 		$someCertificateRotationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateRotationStatus]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	cdmUsages = @(
    /// 		$someCdmCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmCertificateUsage]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	isRubrikManaged = $someBoolean
    /// 	# OPTIONAL
    /// 	rscUsages = @(
    /// 		$someCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsage]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	usageLocations = @(
    /// 		$someCertificateUsageLocation # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsageLocation]) for enum values.
    /// 	)
    /// 	# OPTIONAL
    /// 	keyTypes = @(
    /// 		$someKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.KeyType]) for enum values.
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GlobalCertificateConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Info operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: Info
    /// 
    /// $query = New-RscQueryCertificate -Operation Info
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	certificatePem = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: GetCertificateInfoReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the RunRotationPrechecks operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: RunRotationPrechecks
    /// 
    /// $query = New-RscQueryCertificate -Operation RunRotationPrechecks
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	certificateFids = @(
    /// 		$someString
    /// 	)
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: RunCertificateRotationPrechecksReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the SigningRequest operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: SigningRequest
    /// 
    /// $query = New-RscQueryCertificate -Operation SigningRequest
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# REQUIRED
    /// 	csrFid = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: Csr
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the SigningRequests operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: SigningRequests
    /// 
    /// $query = New-RscQueryCertificate -Operation SigningRequests
    /// 
    /// # OPTIONAL
    /// $query.Var.first = $someInt
    /// # OPTIONAL
    /// $query.Var.after = $someString
    /// # OPTIONAL
    /// $query.Var.last = $someInt
    /// # OPTIONAL
    /// $query.Var.before = $someString
    /// # OPTIONAL
    /// $query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
    /// # OPTIONAL
    /// $query.Var.sortBy = $someCertMgmtSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertMgmtSortBy]) for enum values.
    /// # OPTIONAL
    /// $query.Var.searchTerm = $someString
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: CsrConnection
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    /// <example>
    /// Runs the Validate operation
    /// of the 'Certificates' API domain.
    /// <code>
    /// PS &gt;
    ///
    /// 
    /// # Create an RscQuery object for:
    /// # API Domain:    Certificate
    /// # API Operation: Validate
    /// 
    /// $query = New-RscQueryCertificate -Operation Validate
    /// 
    /// # REQUIRED
    /// $query.Var.input = @{
    /// 	# OPTIONAL
    /// 	certificatePem = $someString
    /// 	# OPTIONAL
    /// 	csrId = $someInt64
    /// 	# OPTIONAL
    /// 	name = $someString
    /// 	# OPTIONAL
    /// 	csrFid = $someString
    /// 	# OPTIONAL
    /// 	privateKey = $someString
    /// }
    /// 
    /// # Execute the query
    /// 
    /// $result = $query | Invoke-Rsc
    /// 
    /// Write-Host $result.GetType().Name # prints: ValidateCertificateReply
    /// 
    /// 
    /// 
    /// </code>
    ///
    /// </example>
    ///
    [CmdletBinding()]
    [Cmdlet(
        "New",
        "RscQueryCertificate",
        DefaultParameterSetName = "Operation")
    ]
    public class New_RscQueryCertificate : RscGqlPSCmdlet
    {
        [Parameter(
            Mandatory = true, 
            ParameterSetName = "Operation",
            HelpMessage = "API Operation. The set of operations depends on the API domain. See reference at: https://github.com/rubrikinc/rubrik-powershell-sdk/blob/main/docs/domains_and_operations.md",
            Position = 0,
            ValueFromPipelineByPropertyName = true,
            ValueFromPipeline = true)]
            [ValidateSet(
                "AssignableGlobalCertificates",
                "AuthoritySettings",
                "Certificates",
                "CertificatesWithKey",
                "ClusterCertificates",
                "ClusterCsr",
                "ClusterWebSigned",
                "GlobalCertificate",
                "GlobalCertificates",
                "Info",
                "RunRotationPrechecks",
                "SigningRequest",
                "SigningRequests",
                "Validate",
                IgnoreCase = true)]
        public string Operation { get; set; } = "";

        internal override string GetOperationParameter()
        {
            return this.Operation;
        }

        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            try
            {
                switch(this.GetOp().OpName())
                {
                    case "AssignableGlobalCertificates":
                        this.ProcessRecord_AssignableGlobalCertificates();
                        break;
                    case "AuthoritySettings":
                        this.ProcessRecord_AuthoritySettings();
                        break;
                    case "Certificates":
                        this.ProcessRecord_Certificates();
                        break;
                    case "CertificatesWithKey":
                        this.ProcessRecord_CertificatesWithKey();
                        break;
                    case "ClusterCertificates":
                        this.ProcessRecord_ClusterCertificates();
                        break;
                    case "ClusterCsr":
                        this.ProcessRecord_ClusterCsr();
                        break;
                    case "ClusterWebSigned":
                        this.ProcessRecord_ClusterWebSigned();
                        break;
                    case "GlobalCertificate":
                        this.ProcessRecord_GlobalCertificate();
                        break;
                    case "GlobalCertificates":
                        this.ProcessRecord_GlobalCertificates();
                        break;
                    case "Info":
                        this.ProcessRecord_Info();
                        break;
                    case "RunRotationPrechecks":
                        this.ProcessRecord_RunRotationPrechecks();
                        break;
                    case "SigningRequest":
                        this.ProcessRecord_SigningRequest();
                        break;
                    case "SigningRequests":
                        this.ProcessRecord_SigningRequests();
                        break;
                    case "Validate":
                        this.ProcessRecord_Validate();
                        break;
                    default:
                        throw new Exception("Unknown Operation " + this.GetOp().OpName());
                }
           }
           catch (Exception ex)
           {
                ThrowTerminatingException(ex);
           }
        }

        // This parameter set invokes a single graphql operation:
        // assignableGlobalCertificates.
        internal void ProcessRecord_AssignableGlobalCertificates()
        {
            this._logger.name += " -AssignableGlobalCertificates";
            // Create new graphql operation assignableGlobalCertificates
            InitQueryAssignableGlobalCertificates();
        }

        // This parameter set invokes a single graphql operation:
        // certificateAuthoritySettings.
        internal void ProcessRecord_AuthoritySettings()
        {
            this._logger.name += " -AuthoritySettings";
            // Create new graphql operation certificateAuthoritySettings
            InitQueryCertificateAuthoritySettings();
        }

        // This parameter set invokes a single graphql operation:
        // certificates.
        internal void ProcessRecord_Certificates()
        {
            this._logger.name += " -Certificates";
            // Create new graphql operation certificates
            InitQueryCertificates();
        }

        // This parameter set invokes a single graphql operation:
        // certificatesWithKey.
        internal void ProcessRecord_CertificatesWithKey()
        {
            this._logger.name += " -CertificatesWithKey";
            // Create new graphql operation certificatesWithKey
            InitQueryCertificatesWithKey();
        }

        // This parameter set invokes a single graphql operation:
        // clusterCertificates.
        internal void ProcessRecord_ClusterCertificates()
        {
            this._logger.name += " -ClusterCertificates";
            // Create new graphql operation clusterCertificates
            InitQueryClusterCertificates();
        }

        // This parameter set invokes a single graphql operation:
        // clusterCsr.
        internal void ProcessRecord_ClusterCsr()
        {
            this._logger.name += " -ClusterCsr";
            // Create new graphql operation clusterCsr
            InitQueryClusterCsr();
        }

        // This parameter set invokes a single graphql operation:
        // clusterWebSignedCertificate.
        internal void ProcessRecord_ClusterWebSigned()
        {
            this._logger.name += " -ClusterWebSigned";
            // Create new graphql operation clusterWebSignedCertificate
            InitQueryClusterWebSignedCertificate();
        }

        // This parameter set invokes a single graphql operation:
        // globalCertificate.
        internal void ProcessRecord_GlobalCertificate()
        {
            this._logger.name += " -GlobalCertificate";
            // Create new graphql operation globalCertificate
            InitQueryGlobalCertificate();
        }

        // This parameter set invokes a single graphql operation:
        // globalCertificates.
        internal void ProcessRecord_GlobalCertificates()
        {
            this._logger.name += " -GlobalCertificates";
            // Create new graphql operation globalCertificates
            InitQueryGlobalCertificates();
        }

        // This parameter set invokes a single graphql operation:
        // certificateInfo.
        internal void ProcessRecord_Info()
        {
            this._logger.name += " -Info";
            // Create new graphql operation certificateInfo
            InitQueryCertificateInfo();
        }

        // This parameter set invokes a single graphql operation:
        // runCertificateRotationPrechecks.
        internal void ProcessRecord_RunRotationPrechecks()
        {
            this._logger.name += " -RunRotationPrechecks";
            // Create new graphql operation runCertificateRotationPrechecks
            InitQueryRunCertificateRotationPrechecks();
        }

        // This parameter set invokes a single graphql operation:
        // certificateSigningRequest.
        internal void ProcessRecord_SigningRequest()
        {
            this._logger.name += " -SigningRequest";
            // Create new graphql operation certificateSigningRequest
            InitQueryCertificateSigningRequest();
        }

        // This parameter set invokes a single graphql operation:
        // certificateSigningRequests.
        internal void ProcessRecord_SigningRequests()
        {
            this._logger.name += " -SigningRequests";
            // Create new graphql operation certificateSigningRequests
            InitQueryCertificateSigningRequests();
        }

        // This parameter set invokes a single graphql operation:
        // validateCertificate.
        internal void ProcessRecord_Validate()
        {
            this._logger.name += " -Validate";
            // Create new graphql operation validateCertificate
            InitQueryValidateCertificate();
        }


        // Create new GraphQL Query:
        // assignableGlobalCertificates(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: GlobalCertificateSortBy
        //     input: GlobalCertificatesQueryInput!
        //   ): GlobalCertificateConnection!
        internal void InitQueryAssignableGlobalCertificates()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "GlobalCertificateSortBy"),
                Tuple.Create("input", "GlobalCertificatesQueryInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryAssignableGlobalCertificates",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: GlobalCertificateSortBy,$input: GlobalCertificatesQueryInput!)",
                "GlobalCertificateConnection",
                Query.AssignableGlobalCertificates,
                Query.AssignableGlobalCertificatesFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someGlobalCertificateSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateSortBy]) for enum values.
# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	searchText = $someString
	# OPTIONAL
	hasKey = $someBoolean
	# OPTIONAL
	statuses = @(
		$someGlobalCertificateStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateStatus]) for enum values.
	)
	# OPTIONAL
	clusterIds = @(
		$someString
	)
	# OPTIONAL
	isTrustedAny = $someBoolean
	# OPTIONAL
	isRscBorn = $someBoolean
	# OPTIONAL
	isCa = $someBoolean
	# OPTIONAL
	issuerTypes = @(
		$someIssuerType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.IssuerType]) for enum values.
	)
	# OPTIONAL
	renewalStatuses = @(
		$someCertificateRotationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateRotationStatus]) for enum values.
	)
	# OPTIONAL
	cdmUsages = @(
		$someCdmCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmCertificateUsage]) for enum values.
	)
	# OPTIONAL
	isRubrikManaged = $someBoolean
	# OPTIONAL
	rscUsages = @(
		$someCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsage]) for enum values.
	)
	# OPTIONAL
	usageLocations = @(
		$someCertificateUsageLocation # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsageLocation]) for enum values.
	)
	# OPTIONAL
	keyTypes = @(
		$someKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.KeyType]) for enum values.
	)
}"
            );
        }

        // Create new GraphQL Query:
        // certificateAuthoritySettings: CertificateAuthoritySettingsReply!
        internal void InitQueryCertificateAuthoritySettings()
        {
            Tuple<string, string>[] argDefs = {
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificateAuthoritySettings",
                "",
                "CertificateAuthoritySettingsReply",
                Query.CertificateAuthoritySettings,
                Query.CertificateAuthoritySettingsFieldSpec,
                @""
            );
        }

        // Create new GraphQL Query:
        // certificates(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: CertMgmtSortBy
        //     searchTerm: String
        //   ): CertificateConnection!
        internal void InitQueryCertificates()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "CertMgmtSortBy"),
                Tuple.Create("searchTerm", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificates",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: CertMgmtSortBy,$searchTerm: String)",
                "CertificateConnection",
                Query.Certificates,
                Query.CertificatesFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someCertMgmtSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertMgmtSortBy]) for enum values.
# OPTIONAL
$query.Var.searchTerm = $someString"
            );
        }

        // Create new GraphQL Query:
        // certificatesWithKey(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //   ): CertificateConnection!
        internal void InitQueryCertificatesWithKey()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificatesWithKey",
                "($first: Int,$after: String,$last: Int,$before: String)",
                "CertificateConnection",
                Query.CertificatesWithKey,
                Query.CertificatesWithKeyFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString"
            );
        }

        // Create new GraphQL Query:
        // clusterCertificates(input: QueryCertificatesInput!): CertificateSummaryListResponse!
        internal void InitQueryClusterCertificates()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "QueryCertificatesInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterCertificates",
                "($input: QueryCertificatesInput!)",
                "CertificateSummaryListResponse",
                Query.ClusterCertificates,
                Query.ClusterCertificatesFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	clusterUuid = $someString
	# OPTIONAL
	description = $someString
	# OPTIONAL
	expiration = $someString
	# OPTIONAL
	hasKey = $someBoolean
	# OPTIONAL
	includeExpired = $someBoolean
	# OPTIONAL
	isTrusted = $someBoolean
	# OPTIONAL
	name = $someString
	# OPTIONAL
	sortBy = $someV1QueryCertificatesRequestSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryCertificatesRequestSortBy]) for enum values.
	# OPTIONAL
	sortOrder = $someV1QueryCertificatesRequestSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.V1QueryCertificatesRequestSortOrder]) for enum values.
	# OPTIONAL
	excludeUsages = @(
		$someExcludeUsages # Call [Enum]::GetValues([RubrikSecurityCloud.Types.ExcludeUsages]) for enum values.
	)
	# OPTIONAL
	isInternal = $someBoolean
	# OPTIONAL
	pemFile = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // clusterCsr(input: GetClusterCsrInput!): ClusterCsr!
        internal void InitQueryClusterCsr()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetClusterCsrInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterCsr",
                "($input: GetClusterCsrInput!)",
                "ClusterCsr",
                Query.ClusterCsr,
                Query.ClusterCsrFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // clusterWebSignedCertificate(input: ClusterWebSignedCertificateInput!): ClusterWebSignedCertificateReply!
        internal void InitQueryClusterWebSignedCertificate()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ClusterWebSignedCertificateInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryClusterWebSignedCertificate",
                "($input: ClusterWebSignedCertificateInput!)",
                "ClusterWebSignedCertificateReply",
                Query.ClusterWebSignedCertificate,
                Query.ClusterWebSignedCertificateFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	id = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // globalCertificate(certificateId: String!): GlobalCertificate!
        internal void InitQueryGlobalCertificate()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("certificateId", "String!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGlobalCertificate",
                "($certificateId: String!)",
                "GlobalCertificate",
                Query.GlobalCertificate,
                Query.GlobalCertificateFieldSpec,
                @"# REQUIRED
$query.Var.certificateId = $someString"
            );
        }

        // Create new GraphQL Query:
        // globalCertificates(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: GlobalCertificateSortBy
        //     input: GlobalCertificatesQueryInput!
        //   ): GlobalCertificateConnection!
        internal void InitQueryGlobalCertificates()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "GlobalCertificateSortBy"),
                Tuple.Create("input", "GlobalCertificatesQueryInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryGlobalCertificates",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: GlobalCertificateSortBy,$input: GlobalCertificatesQueryInput!)",
                "GlobalCertificateConnection",
                Query.GlobalCertificates,
                Query.GlobalCertificatesFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someGlobalCertificateSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateSortBy]) for enum values.
# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	searchText = $someString
	# OPTIONAL
	hasKey = $someBoolean
	# OPTIONAL
	statuses = @(
		$someGlobalCertificateStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.GlobalCertificateStatus]) for enum values.
	)
	# OPTIONAL
	clusterIds = @(
		$someString
	)
	# OPTIONAL
	isTrustedAny = $someBoolean
	# OPTIONAL
	isRscBorn = $someBoolean
	# OPTIONAL
	isCa = $someBoolean
	# OPTIONAL
	issuerTypes = @(
		$someIssuerType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.IssuerType]) for enum values.
	)
	# OPTIONAL
	renewalStatuses = @(
		$someCertificateRotationStatus # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateRotationStatus]) for enum values.
	)
	# OPTIONAL
	cdmUsages = @(
		$someCdmCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CdmCertificateUsage]) for enum values.
	)
	# OPTIONAL
	isRubrikManaged = $someBoolean
	# OPTIONAL
	rscUsages = @(
		$someCertificateUsage # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsage]) for enum values.
	)
	# OPTIONAL
	usageLocations = @(
		$someCertificateUsageLocation # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertificateUsageLocation]) for enum values.
	)
	# OPTIONAL
	keyTypes = @(
		$someKeyType # Call [Enum]::GetValues([RubrikSecurityCloud.Types.KeyType]) for enum values.
	)
}"
            );
        }

        // Create new GraphQL Query:
        // certificateInfo(input: GetCertificateInfoInput!): GetCertificateInfoReply!
        internal void InitQueryCertificateInfo()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetCertificateInfoInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificateInfo",
                "($input: GetCertificateInfoInput!)",
                "GetCertificateInfoReply",
                Query.CertificateInfo,
                Query.CertificateInfoFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	certificatePem = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // runCertificateRotationPrechecks(input: RunCertificateRotationPrechecksInput!): RunCertificateRotationPrechecksReply!
        internal void InitQueryRunCertificateRotationPrechecks()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "RunCertificateRotationPrechecksInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryRunCertificateRotationPrechecks",
                "($input: RunCertificateRotationPrechecksInput!)",
                "RunCertificateRotationPrechecksReply",
                Query.RunCertificateRotationPrechecks,
                Query.RunCertificateRotationPrechecksFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	certificateFids = @(
		$someString
	)
}"
            );
        }

        // Create new GraphQL Query:
        // certificateSigningRequest(input: GetCsrInput!): Csr!
        internal void InitQueryCertificateSigningRequest()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "GetCsrInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificateSigningRequest",
                "($input: GetCsrInput!)",
                "Csr",
                Query.CertificateSigningRequest,
                Query.CertificateSigningRequestFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# REQUIRED
	csrFid = $someString
}"
            );
        }

        // Create new GraphQL Query:
        // certificateSigningRequests(
        //     first: Int
        //     after: String
        //     last: Int
        //     before: String
        //     sortOrder: SortOrder
        //     sortBy: CertMgmtSortBy
        //     searchTerm: String
        //   ): CsrConnection!
        internal void InitQueryCertificateSigningRequests()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("first", "Int"),
                Tuple.Create("after", "String"),
                Tuple.Create("last", "Int"),
                Tuple.Create("before", "String"),
                Tuple.Create("sortOrder", "SortOrder"),
                Tuple.Create("sortBy", "CertMgmtSortBy"),
                Tuple.Create("searchTerm", "String"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryCertificateSigningRequests",
                "($first: Int,$after: String,$last: Int,$before: String,$sortOrder: SortOrder,$sortBy: CertMgmtSortBy,$searchTerm: String)",
                "CsrConnection",
                Query.CertificateSigningRequests,
                Query.CertificateSigningRequestsFieldSpec,
                @"# OPTIONAL
$query.Var.first = $someInt
# OPTIONAL
$query.Var.after = $someString
# OPTIONAL
$query.Var.last = $someInt
# OPTIONAL
$query.Var.before = $someString
# OPTIONAL
$query.Var.sortOrder = $someSortOrder # Call [Enum]::GetValues([RubrikSecurityCloud.Types.SortOrder]) for enum values.
# OPTIONAL
$query.Var.sortBy = $someCertMgmtSortBy # Call [Enum]::GetValues([RubrikSecurityCloud.Types.CertMgmtSortBy]) for enum values.
# OPTIONAL
$query.Var.searchTerm = $someString"
            );
        }

        // Create new GraphQL Query:
        // validateCertificate(input: ValidateCertificateInput!): ValidateCertificateReply!
        internal void InitQueryValidateCertificate()
        {
            Tuple<string, string>[] argDefs = {
                Tuple.Create("input", "ValidateCertificateInput!"),
            };
            Initialize(
                argDefs,
                "query",
                "QueryValidateCertificate",
                "($input: ValidateCertificateInput!)",
                "ValidateCertificateReply",
                Query.ValidateCertificate,
                Query.ValidateCertificateFieldSpec,
                @"# REQUIRED
$query.Var.input = @{
	# OPTIONAL
	certificatePem = $someString
	# OPTIONAL
	csrId = $someInt64
	# OPTIONAL
	name = $someString
	# OPTIONAL
	csrFid = $someString
	# OPTIONAL
	privateKey = $someString
}"
            );
        }


    } // class New_RscQueryCertificate
}