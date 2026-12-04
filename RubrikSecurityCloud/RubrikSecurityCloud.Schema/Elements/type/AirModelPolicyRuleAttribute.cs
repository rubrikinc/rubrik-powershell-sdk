// AirModelPolicyRuleAttribute.cs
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
    #region AirModelPolicyRuleAttribute
    public class AirModelPolicyRuleAttribute: BaseType
    {
        #region members

        //      C# -> AirModelStatus? ModelStatus
        // GraphQL -> modelStatus: AirModelStatus (enum)
        [JsonProperty("modelStatus")]
        public AirModelStatus? ModelStatus { get; set; }

        //      C# -> AirPolicyStringList? ModelNames
        // GraphQL -> modelNames: AirPolicyStringList (type)
        [JsonProperty("modelNames")]
        public AirPolicyStringList? ModelNames { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirModelPolicyRuleAttribute";
    }

    public AirModelPolicyRuleAttribute Set(
        AirModelStatus? ModelStatus = null,
        AirPolicyStringList? ModelNames = null
    ) 
    {
        if ( ModelStatus != null ) {
            this.ModelStatus = ModelStatus;
        }
        if ( ModelNames != null ) {
            this.ModelNames = ModelNames;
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
        //      C# -> AirModelStatus? ModelStatus
        // GraphQL -> modelStatus: AirModelStatus (enum)
        if (this.ModelStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "modelStatus\n" ;
            } else {
                s += ind + "modelStatus\n" ;
            }
        }
        //      C# -> AirPolicyStringList? ModelNames
        // GraphQL -> modelNames: AirPolicyStringList (type)
        if (this.ModelNames != null) {
            var fspec = this.ModelNames.AsFieldSpec(conf.Child("modelNames"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "modelNames" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AirModelStatus? ModelStatus
        // GraphQL -> modelStatus: AirModelStatus (enum)
        if (ec.Includes("modelStatus",true))
        {
            if(this.ModelStatus == null) {

                this.ModelStatus = new AirModelStatus();

            } else {


            }
        }
        else if (this.ModelStatus != null && ec.Excludes("modelStatus",true))
        {
            this.ModelStatus = null;
        }
        //      C# -> AirPolicyStringList? ModelNames
        // GraphQL -> modelNames: AirPolicyStringList (type)
        if (ec.Includes("modelNames",false))
        {
            if(this.ModelNames == null) {

                this.ModelNames = new AirPolicyStringList();
                this.ModelNames.ApplyExploratoryFieldSpec(ec.NewChild("modelNames"));

            } else {

                this.ModelNames.ApplyExploratoryFieldSpec(ec.NewChild("modelNames"));

            }
        }
        else if (this.ModelNames != null && ec.Excludes("modelNames",false))
        {
            this.ModelNames = null;
        }
    }


    #endregion

    } // class AirModelPolicyRuleAttribute
    
    #endregion

    public static class ListAirModelPolicyRuleAttributeExtensions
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
            this List<AirModelPolicyRuleAttribute> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirModelPolicyRuleAttribute> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirModelPolicyRuleAttribute> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirModelPolicyRuleAttribute());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirModelPolicyRuleAttribute> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types