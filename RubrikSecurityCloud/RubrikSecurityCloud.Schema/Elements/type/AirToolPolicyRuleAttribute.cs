// AirToolPolicyRuleAttribute.cs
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
    #region AirToolPolicyRuleAttribute
    public class AirToolPolicyRuleAttribute: BaseType
    {
        #region members

        //      C# -> AirToolStatus? ToolStatus
        // GraphQL -> toolStatus: AirToolStatus (enum)
        [JsonProperty("toolStatus")]
        public AirToolStatus? ToolStatus { get; set; }

        //      C# -> AirPolicyActionTypes? ActionTypes
        // GraphQL -> actionTypes: AirPolicyActionTypes (type)
        [JsonProperty("actionTypes")]
        public AirPolicyActionTypes? ActionTypes { get; set; }

        //      C# -> AirPolicyStringList? Ids
        // GraphQL -> ids: AirPolicyStringList (type)
        [JsonProperty("ids")]
        public AirPolicyStringList? Ids { get; set; }

        //      C# -> AirPolicyStringList? ToolNames
        // GraphQL -> toolNames: AirPolicyStringList (type)
        [JsonProperty("toolNames")]
        public AirPolicyStringList? ToolNames { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirToolPolicyRuleAttribute";
    }

    public AirToolPolicyRuleAttribute Set(
        AirToolStatus? ToolStatus = null,
        AirPolicyActionTypes? ActionTypes = null,
        AirPolicyStringList? Ids = null,
        AirPolicyStringList? ToolNames = null
    ) 
    {
        if ( ToolStatus != null ) {
            this.ToolStatus = ToolStatus;
        }
        if ( ActionTypes != null ) {
            this.ActionTypes = ActionTypes;
        }
        if ( Ids != null ) {
            this.Ids = Ids;
        }
        if ( ToolNames != null ) {
            this.ToolNames = ToolNames;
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
        //      C# -> AirToolStatus? ToolStatus
        // GraphQL -> toolStatus: AirToolStatus (enum)
        if (this.ToolStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "toolStatus\n" ;
            } else {
                s += ind + "toolStatus\n" ;
            }
        }
        //      C# -> AirPolicyActionTypes? ActionTypes
        // GraphQL -> actionTypes: AirPolicyActionTypes (type)
        if (this.ActionTypes != null) {
            var fspec = this.ActionTypes.AsFieldSpec(conf.Child("actionTypes"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "actionTypes" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirPolicyStringList? Ids
        // GraphQL -> ids: AirPolicyStringList (type)
        if (this.Ids != null) {
            var fspec = this.Ids.AsFieldSpec(conf.Child("ids"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "ids" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirPolicyStringList? ToolNames
        // GraphQL -> toolNames: AirPolicyStringList (type)
        if (this.ToolNames != null) {
            var fspec = this.ToolNames.AsFieldSpec(conf.Child("toolNames"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "toolNames" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AirToolStatus? ToolStatus
        // GraphQL -> toolStatus: AirToolStatus (enum)
        if (ec.Includes("toolStatus",true))
        {
            if(this.ToolStatus == null) {

                this.ToolStatus = new AirToolStatus();

            } else {


            }
        }
        else if (this.ToolStatus != null && ec.Excludes("toolStatus",true))
        {
            this.ToolStatus = null;
        }
        //      C# -> AirPolicyActionTypes? ActionTypes
        // GraphQL -> actionTypes: AirPolicyActionTypes (type)
        if (ec.Includes("actionTypes",false))
        {
            if(this.ActionTypes == null) {

                this.ActionTypes = new AirPolicyActionTypes();
                this.ActionTypes.ApplyExploratoryFieldSpec(ec.NewChild("actionTypes"));

            } else {

                this.ActionTypes.ApplyExploratoryFieldSpec(ec.NewChild("actionTypes"));

            }
        }
        else if (this.ActionTypes != null && ec.Excludes("actionTypes",false))
        {
            this.ActionTypes = null;
        }
        //      C# -> AirPolicyStringList? Ids
        // GraphQL -> ids: AirPolicyStringList (type)
        if (ec.Includes("ids",false))
        {
            if(this.Ids == null) {

                this.Ids = new AirPolicyStringList();
                this.Ids.ApplyExploratoryFieldSpec(ec.NewChild("ids"));

            } else {

                this.Ids.ApplyExploratoryFieldSpec(ec.NewChild("ids"));

            }
        }
        else if (this.Ids != null && ec.Excludes("ids",false))
        {
            this.Ids = null;
        }
        //      C# -> AirPolicyStringList? ToolNames
        // GraphQL -> toolNames: AirPolicyStringList (type)
        if (ec.Includes("toolNames",false))
        {
            if(this.ToolNames == null) {

                this.ToolNames = new AirPolicyStringList();
                this.ToolNames.ApplyExploratoryFieldSpec(ec.NewChild("toolNames"));

            } else {

                this.ToolNames.ApplyExploratoryFieldSpec(ec.NewChild("toolNames"));

            }
        }
        else if (this.ToolNames != null && ec.Excludes("toolNames",false))
        {
            this.ToolNames = null;
        }
    }


    #endregion

    } // class AirToolPolicyRuleAttribute
    
    #endregion

    public static class ListAirToolPolicyRuleAttributeExtensions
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
            this List<AirToolPolicyRuleAttribute> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirToolPolicyRuleAttribute> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirToolPolicyRuleAttribute> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirToolPolicyRuleAttribute());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirToolPolicyRuleAttribute> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types