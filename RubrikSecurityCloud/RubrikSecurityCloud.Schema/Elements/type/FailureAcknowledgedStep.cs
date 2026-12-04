// FailureAcknowledgedStep.cs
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
    #region FailureAcknowledgedStep
    public class FailureAcknowledgedStep: BaseType
    {
        #region members

        //      C# -> ForestRecoveryStep? Step
        // GraphQL -> step: ForestRecoveryStep! (enum)
        [JsonProperty("step")]
        public ForestRecoveryStep? Step { get; set; }

        //      C# -> System.String? AcknowledgedByUser
        // GraphQL -> acknowledgedByUser: String! (scalar)
        [JsonProperty("acknowledgedByUser")]
        public System.String? AcknowledgedByUser { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "FailureAcknowledgedStep";
    }

    public FailureAcknowledgedStep Set(
        ForestRecoveryStep? Step = null,
        System.String? AcknowledgedByUser = null
    ) 
    {
        if ( Step != null ) {
            this.Step = Step;
        }
        if ( AcknowledgedByUser != null ) {
            this.AcknowledgedByUser = AcknowledgedByUser;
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
        //      C# -> ForestRecoveryStep? Step
        // GraphQL -> step: ForestRecoveryStep! (enum)
        if (this.Step != null) {
            if (conf.Flat) {
                s += conf.Prefix + "step\n" ;
            } else {
                s += ind + "step\n" ;
            }
        }
        //      C# -> System.String? AcknowledgedByUser
        // GraphQL -> acknowledgedByUser: String! (scalar)
        if (this.AcknowledgedByUser != null) {
            if (conf.Flat) {
                s += conf.Prefix + "acknowledgedByUser\n" ;
            } else {
                s += ind + "acknowledgedByUser\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ForestRecoveryStep? Step
        // GraphQL -> step: ForestRecoveryStep! (enum)
        if (ec.Includes("step",true))
        {
            if(this.Step == null) {

                this.Step = new ForestRecoveryStep();

            } else {


            }
        }
        else if (this.Step != null && ec.Excludes("step",true))
        {
            this.Step = null;
        }
        //      C# -> System.String? AcknowledgedByUser
        // GraphQL -> acknowledgedByUser: String! (scalar)
        if (ec.Includes("acknowledgedByUser",true))
        {
            if(this.AcknowledgedByUser == null) {

                this.AcknowledgedByUser = "FETCH";

            } else {


            }
        }
        else if (this.AcknowledgedByUser != null && ec.Excludes("acknowledgedByUser",true))
        {
            this.AcknowledgedByUser = null;
        }
    }


    #endregion

    } // class FailureAcknowledgedStep
    
    #endregion

    public static class ListFailureAcknowledgedStepExtensions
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
            this List<FailureAcknowledgedStep> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<FailureAcknowledgedStep> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<FailureAcknowledgedStep> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new FailureAcknowledgedStep());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<FailureAcknowledgedStep> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types