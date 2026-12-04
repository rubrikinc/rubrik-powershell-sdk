// OpenstackProxyVmPolicyValidationReport.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Reflection;
using System.Text.RegularExpressions;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region OpenstackProxyVmPolicyValidationReport
    public class OpenstackProxyVmPolicyValidationReport: BaseType
    {
        #region members

        //      C# -> OpenstackProxyVmPolicyValidationReportOverallStatus? OverallStatus
        // GraphQL -> overallStatus: OpenstackProxyVmPolicyValidationReportOverallStatus! (enum)
        [JsonProperty("overallStatus")]
        public OpenstackProxyVmPolicyValidationReportOverallStatus? OverallStatus { get; set; }

        //      C# -> List<OpenstackProxyVmPolicyValidationFinding>? Findings
        // GraphQL -> findings: [OpenstackProxyVmPolicyValidationFinding!]! (type)
        [JsonProperty("findings")]
        public List<OpenstackProxyVmPolicyValidationFinding>? Findings { get; set; }

        //      C# -> List<OpenstackDeploymentProjectStandbyTotal>? StandbyTotals
        // GraphQL -> standbyTotals: [OpenstackDeploymentProjectStandbyTotal!]! (type)
        [JsonProperty("standbyTotals")]
        public List<OpenstackDeploymentProjectStandbyTotal>? StandbyTotals { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OpenstackProxyVmPolicyValidationReport";
    }

    public OpenstackProxyVmPolicyValidationReport Set(
        OpenstackProxyVmPolicyValidationReportOverallStatus? OverallStatus = null,
        List<OpenstackProxyVmPolicyValidationFinding>? Findings = null,
        List<OpenstackDeploymentProjectStandbyTotal>? StandbyTotals = null
    ) 
    {
        if ( OverallStatus != null ) {
            this.OverallStatus = OverallStatus;
        }
        if ( Findings != null ) {
            this.Findings = Findings;
        }
        if ( StandbyTotals != null ) {
            this.StandbyTotals = StandbyTotals;
        }
        return this;
    }

        //[JsonIgnore]
    // AsFieldSpec returns a string that denotes what
    // fields are not null, recursively for non-scalar fields.
    public override string AsFieldSpec(FieldSpecConfig? conf=null)
    {
        conf=(conf==null)?new FieldSpecConfig():conf;
        if (this.IsComposite() && ! conf.IgnoreComposition) {
            return InterfaceHelper.CompositeAsFieldSpec((BaseType)this, conf);
        }
        string ind = conf.IndentStr();
        string s = "";
        //      C# -> OpenstackProxyVmPolicyValidationReportOverallStatus? OverallStatus
        // GraphQL -> overallStatus: OpenstackProxyVmPolicyValidationReportOverallStatus! (enum)
        if (this.OverallStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "overallStatus\n" ;
            } else {
                s += ind + "overallStatus\n" ;
            }
        }
        //      C# -> List<OpenstackProxyVmPolicyValidationFinding>? Findings
        // GraphQL -> findings: [OpenstackProxyVmPolicyValidationFinding!]! (type)
        if (this.Findings != null) {
            var fspec = this.Findings.AsFieldSpec(conf.Child("findings"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "findings" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<OpenstackDeploymentProjectStandbyTotal>? StandbyTotals
        // GraphQL -> standbyTotals: [OpenstackDeploymentProjectStandbyTotal!]! (type)
        if (this.StandbyTotals != null) {
            var fspec = this.StandbyTotals.AsFieldSpec(conf.Child("standbyTotals"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "standbyTotals" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OpenstackProxyVmPolicyValidationReportOverallStatus? OverallStatus
        // GraphQL -> overallStatus: OpenstackProxyVmPolicyValidationReportOverallStatus! (enum)
        if (ec.Includes("overallStatus",true))
        {
            if(this.OverallStatus == null) {

                this.OverallStatus = new OpenstackProxyVmPolicyValidationReportOverallStatus();

            } else {


            }
        }
        else if (this.OverallStatus != null && ec.Excludes("overallStatus",true))
        {
            this.OverallStatus = null;
        }
        //      C# -> List<OpenstackProxyVmPolicyValidationFinding>? Findings
        // GraphQL -> findings: [OpenstackProxyVmPolicyValidationFinding!]! (type)
        if (ec.Includes("findings",false))
        {
            if(this.Findings == null) {

                this.Findings = new List<OpenstackProxyVmPolicyValidationFinding>();
                this.Findings.ApplyExploratoryFieldSpec(ec.NewChild("findings"));

            } else {

                this.Findings.ApplyExploratoryFieldSpec(ec.NewChild("findings"));

            }
        }
        else if (this.Findings != null && ec.Excludes("findings",false))
        {
            this.Findings = null;
        }
        //      C# -> List<OpenstackDeploymentProjectStandbyTotal>? StandbyTotals
        // GraphQL -> standbyTotals: [OpenstackDeploymentProjectStandbyTotal!]! (type)
        if (ec.Includes("standbyTotals",false))
        {
            if(this.StandbyTotals == null) {

                this.StandbyTotals = new List<OpenstackDeploymentProjectStandbyTotal>();
                this.StandbyTotals.ApplyExploratoryFieldSpec(ec.NewChild("standbyTotals"));

            } else {

                this.StandbyTotals.ApplyExploratoryFieldSpec(ec.NewChild("standbyTotals"));

            }
        }
        else if (this.StandbyTotals != null && ec.Excludes("standbyTotals",false))
        {
            this.StandbyTotals = null;
        }
    }


    #endregion

    } // class OpenstackProxyVmPolicyValidationReport
    
    #endregion

    public static class ListOpenstackProxyVmPolicyValidationReportExtensions
    {
        // This SDK uses the convention of defining field specs as
        // the collection of properties that are not null in an object.
        // When creating a field spec for an object, we look at whether
        // the object is a list or not, and whether it implements an interface
        // or not. The following are the possible combinations:
        // S or L: single object or list object
        // SD or II: self-defined or interface-implementing
        // | S/L | SD/II | How fied spec is created
        // |-----|-------|-------------------------
        // | S   | SD    | all properties (including nested objects) that are not null are included in the field spec.
        // | L   | SD    | the field spec of the first item in the list is used. Other items are ignored.
        // | S   | II    | same as S-SD if object is not composite. If object is composite, the field spec of each item in the composition is included as an inline fragment (... on)
        // | L   | II    | the field spec of each item in the list is included as an inline fragment (... on)
        //
        // Note that L-II means that each item in the list is II (not the list itself).
        // This function handles L-SD and L-II cases.
        public static string AsFieldSpec(
            this List<OpenstackProxyVmPolicyValidationReport> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OpenstackProxyVmPolicyValidationReport> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OpenstackProxyVmPolicyValidationReport> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OpenstackProxyVmPolicyValidationReport());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OpenstackProxyVmPolicyValidationReport> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types