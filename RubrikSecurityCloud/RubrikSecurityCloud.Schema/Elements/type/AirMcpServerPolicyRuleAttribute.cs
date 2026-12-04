// AirMcpServerPolicyRuleAttribute.cs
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
    #region AirMcpServerPolicyRuleAttribute
    public class AirMcpServerPolicyRuleAttribute: BaseType
    {
        #region members

        //      C# -> AirMcpServerStatus? ServerStatus
        // GraphQL -> serverStatus: AirMcpServerStatus (enum)
        [JsonProperty("serverStatus")]
        public AirMcpServerStatus? ServerStatus { get; set; }

        //      C# -> AirPolicyStringList? Digests
        // GraphQL -> digests: AirPolicyStringList (type)
        [JsonProperty("digests")]
        public AirPolicyStringList? Digests { get; set; }

        //      C# -> AirPolicyStringList? Names
        // GraphQL -> names: AirPolicyStringList (type)
        [JsonProperty("names")]
        public AirPolicyStringList? Names { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirMcpServerPolicyRuleAttribute";
    }

    public AirMcpServerPolicyRuleAttribute Set(
        AirMcpServerStatus? ServerStatus = null,
        AirPolicyStringList? Digests = null,
        AirPolicyStringList? Names = null
    ) 
    {
        if ( ServerStatus != null ) {
            this.ServerStatus = ServerStatus;
        }
        if ( Digests != null ) {
            this.Digests = Digests;
        }
        if ( Names != null ) {
            this.Names = Names;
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
        //      C# -> AirMcpServerStatus? ServerStatus
        // GraphQL -> serverStatus: AirMcpServerStatus (enum)
        if (this.ServerStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "serverStatus\n" ;
            } else {
                s += ind + "serverStatus\n" ;
            }
        }
        //      C# -> AirPolicyStringList? Digests
        // GraphQL -> digests: AirPolicyStringList (type)
        if (this.Digests != null) {
            var fspec = this.Digests.AsFieldSpec(conf.Child("digests"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "digests" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirPolicyStringList? Names
        // GraphQL -> names: AirPolicyStringList (type)
        if (this.Names != null) {
            var fspec = this.Names.AsFieldSpec(conf.Child("names"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "names" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AirMcpServerStatus? ServerStatus
        // GraphQL -> serverStatus: AirMcpServerStatus (enum)
        if (ec.Includes("serverStatus",true))
        {
            if(this.ServerStatus == null) {

                this.ServerStatus = new AirMcpServerStatus();

            } else {


            }
        }
        else if (this.ServerStatus != null && ec.Excludes("serverStatus",true))
        {
            this.ServerStatus = null;
        }
        //      C# -> AirPolicyStringList? Digests
        // GraphQL -> digests: AirPolicyStringList (type)
        if (ec.Includes("digests",false))
        {
            if(this.Digests == null) {

                this.Digests = new AirPolicyStringList();
                this.Digests.ApplyExploratoryFieldSpec(ec.NewChild("digests"));

            } else {

                this.Digests.ApplyExploratoryFieldSpec(ec.NewChild("digests"));

            }
        }
        else if (this.Digests != null && ec.Excludes("digests",false))
        {
            this.Digests = null;
        }
        //      C# -> AirPolicyStringList? Names
        // GraphQL -> names: AirPolicyStringList (type)
        if (ec.Includes("names",false))
        {
            if(this.Names == null) {

                this.Names = new AirPolicyStringList();
                this.Names.ApplyExploratoryFieldSpec(ec.NewChild("names"));

            } else {

                this.Names.ApplyExploratoryFieldSpec(ec.NewChild("names"));

            }
        }
        else if (this.Names != null && ec.Excludes("names",false))
        {
            this.Names = null;
        }
    }


    #endregion

    } // class AirMcpServerPolicyRuleAttribute
    
    #endregion

    public static class ListAirMcpServerPolicyRuleAttributeExtensions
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
            this List<AirMcpServerPolicyRuleAttribute> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirMcpServerPolicyRuleAttribute> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirMcpServerPolicyRuleAttribute> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirMcpServerPolicyRuleAttribute());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirMcpServerPolicyRuleAttribute> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types