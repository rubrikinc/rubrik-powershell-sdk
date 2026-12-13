// OktaWorkflowDataTable.cs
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
    #region OktaWorkflowDataTable
 
    public class OktaWorkflowDataTable: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> System.Int32? AssociatedWorkflowCount
        // GraphQL -> associatedWorkflowCount: Int! (scalar)
        [JsonProperty("associatedWorkflowCount")]
        public System.Int32? AssociatedWorkflowCount { get; set; }

        //      C# -> DateTime? CreatedOn
        // GraphQL -> createdOn: DateTime (scalar)
        [JsonProperty("createdOn")]
        public DateTime? CreatedOn { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? RowCount
        // GraphQL -> rowCount: Int! (scalar)
        [JsonProperty("rowCount")]
        public System.Int32? RowCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaWorkflowDataTable";
    }

    public OktaWorkflowDataTable Set(
        System.Int32? AssociatedWorkflowCount = null,
        DateTime? CreatedOn = null,
        System.String? Id = null,
        System.String? Name = null,
        System.Int32? RowCount = null
    ) 
    {
        if ( AssociatedWorkflowCount != null ) {
            this.AssociatedWorkflowCount = AssociatedWorkflowCount;
        }
        if ( CreatedOn != null ) {
            this.CreatedOn = CreatedOn;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( RowCount != null ) {
            this.RowCount = RowCount;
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
        //      C# -> System.Int32? AssociatedWorkflowCount
        // GraphQL -> associatedWorkflowCount: Int! (scalar)
        if (this.AssociatedWorkflowCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "associatedWorkflowCount\n" ;
            } else {
                s += ind + "associatedWorkflowCount\n" ;
            }
        }
        //      C# -> DateTime? CreatedOn
        // GraphQL -> createdOn: DateTime (scalar)
        if (this.CreatedOn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "createdOn\n" ;
            } else {
                s += ind + "createdOn\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> System.Int32? RowCount
        // GraphQL -> rowCount: Int! (scalar)
        if (this.RowCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rowCount\n" ;
            } else {
                s += ind + "rowCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? AssociatedWorkflowCount
        // GraphQL -> associatedWorkflowCount: Int! (scalar)
        if (ec.Includes("associatedWorkflowCount",true))
        {
            if(this.AssociatedWorkflowCount == null) {

                this.AssociatedWorkflowCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AssociatedWorkflowCount != null && ec.Excludes("associatedWorkflowCount",true))
        {
            this.AssociatedWorkflowCount = null;
        }
        //      C# -> DateTime? CreatedOn
        // GraphQL -> createdOn: DateTime (scalar)
        if (ec.Includes("createdOn",true))
        {
            if(this.CreatedOn == null) {

                this.CreatedOn = new DateTime();

            } else {


            }
        }
        else if (this.CreatedOn != null && ec.Excludes("createdOn",true))
        {
            this.CreatedOn = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> System.Int32? RowCount
        // GraphQL -> rowCount: Int! (scalar)
        if (ec.Includes("rowCount",true))
        {
            if(this.RowCount == null) {

                this.RowCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.RowCount != null && ec.Excludes("rowCount",true))
        {
            this.RowCount = null;
        }
    }


    #endregion

    } // class OktaWorkflowDataTable
    
    #endregion

    public static class ListOktaWorkflowDataTableExtensions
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
            this List<OktaWorkflowDataTable> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaWorkflowDataTable> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaWorkflowDataTable> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaWorkflowDataTable());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaWorkflowDataTable> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types