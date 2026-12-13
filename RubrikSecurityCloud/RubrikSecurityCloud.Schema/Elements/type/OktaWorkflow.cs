// OktaWorkflow.cs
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
    #region OktaWorkflow
 
    public class OktaWorkflow: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaWorkflowStatus? Status
        // GraphQL -> status: OktaWorkflowStatus! (enum)
        [JsonProperty("status")]
        public OktaWorkflowStatus? Status { get; set; }

        //      C# -> OktaWorkflowType? Type
        // GraphQL -> type: OktaWorkflowType! (enum)
        [JsonProperty("type")]
        public OktaWorkflowType? Type { get; set; }

        //      C# -> System.Int32? CallerFlowCount
        // GraphQL -> callerFlowCount: Int! (scalar)
        [JsonProperty("callerFlowCount")]
        public System.Int32? CallerFlowCount { get; set; }

        //      C# -> System.Int32? ConnectionCount
        // GraphQL -> connectionCount: Int! (scalar)
        [JsonProperty("connectionCount")]
        public System.Int32? ConnectionCount { get; set; }

        //      C# -> System.Int32? DataTableCount
        // GraphQL -> dataTableCount: Int! (scalar)
        [JsonProperty("dataTableCount")]
        public System.Int32? DataTableCount { get; set; }

        //      C# -> System.String? FolderPath
        // GraphQL -> folderPath: String! (scalar)
        [JsonProperty("folderPath")]
        public System.String? FolderPath { get; set; }

        //      C# -> System.Int32? HelperFlowCount
        // GraphQL -> helperFlowCount: Int! (scalar)
        [JsonProperty("helperFlowCount")]
        public System.Int32? HelperFlowCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaWorkflow";
    }

    public OktaWorkflow Set(
        OktaWorkflowStatus? Status = null,
        OktaWorkflowType? Type = null,
        System.Int32? CallerFlowCount = null,
        System.Int32? ConnectionCount = null,
        System.Int32? DataTableCount = null,
        System.String? FolderPath = null,
        System.Int32? HelperFlowCount = null,
        System.String? Id = null,
        System.String? Name = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Type != null ) {
            this.Type = Type;
        }
        if ( CallerFlowCount != null ) {
            this.CallerFlowCount = CallerFlowCount;
        }
        if ( ConnectionCount != null ) {
            this.ConnectionCount = ConnectionCount;
        }
        if ( DataTableCount != null ) {
            this.DataTableCount = DataTableCount;
        }
        if ( FolderPath != null ) {
            this.FolderPath = FolderPath;
        }
        if ( HelperFlowCount != null ) {
            this.HelperFlowCount = HelperFlowCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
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
        //      C# -> OktaWorkflowStatus? Status
        // GraphQL -> status: OktaWorkflowStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaWorkflowType? Type
        // GraphQL -> type: OktaWorkflowType! (enum)
        if (this.Type != null) {
            if (conf.Flat) {
                s += conf.Prefix + "type\n" ;
            } else {
                s += ind + "type\n" ;
            }
        }
        //      C# -> System.Int32? CallerFlowCount
        // GraphQL -> callerFlowCount: Int! (scalar)
        if (this.CallerFlowCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "callerFlowCount\n" ;
            } else {
                s += ind + "callerFlowCount\n" ;
            }
        }
        //      C# -> System.Int32? ConnectionCount
        // GraphQL -> connectionCount: Int! (scalar)
        if (this.ConnectionCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "connectionCount\n" ;
            } else {
                s += ind + "connectionCount\n" ;
            }
        }
        //      C# -> System.Int32? DataTableCount
        // GraphQL -> dataTableCount: Int! (scalar)
        if (this.DataTableCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dataTableCount\n" ;
            } else {
                s += ind + "dataTableCount\n" ;
            }
        }
        //      C# -> System.String? FolderPath
        // GraphQL -> folderPath: String! (scalar)
        if (this.FolderPath != null) {
            if (conf.Flat) {
                s += conf.Prefix + "folderPath\n" ;
            } else {
                s += ind + "folderPath\n" ;
            }
        }
        //      C# -> System.Int32? HelperFlowCount
        // GraphQL -> helperFlowCount: Int! (scalar)
        if (this.HelperFlowCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "helperFlowCount\n" ;
            } else {
                s += ind + "helperFlowCount\n" ;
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
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaWorkflowStatus? Status
        // GraphQL -> status: OktaWorkflowStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaWorkflowStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaWorkflowType? Type
        // GraphQL -> type: OktaWorkflowType! (enum)
        if (ec.Includes("type",true))
        {
            if(this.Type == null) {

                this.Type = new OktaWorkflowType();

            } else {


            }
        }
        else if (this.Type != null && ec.Excludes("type",true))
        {
            this.Type = null;
        }
        //      C# -> System.Int32? CallerFlowCount
        // GraphQL -> callerFlowCount: Int! (scalar)
        if (ec.Includes("callerFlowCount",true))
        {
            if(this.CallerFlowCount == null) {

                this.CallerFlowCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.CallerFlowCount != null && ec.Excludes("callerFlowCount",true))
        {
            this.CallerFlowCount = null;
        }
        //      C# -> System.Int32? ConnectionCount
        // GraphQL -> connectionCount: Int! (scalar)
        if (ec.Includes("connectionCount",true))
        {
            if(this.ConnectionCount == null) {

                this.ConnectionCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ConnectionCount != null && ec.Excludes("connectionCount",true))
        {
            this.ConnectionCount = null;
        }
        //      C# -> System.Int32? DataTableCount
        // GraphQL -> dataTableCount: Int! (scalar)
        if (ec.Includes("dataTableCount",true))
        {
            if(this.DataTableCount == null) {

                this.DataTableCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.DataTableCount != null && ec.Excludes("dataTableCount",true))
        {
            this.DataTableCount = null;
        }
        //      C# -> System.String? FolderPath
        // GraphQL -> folderPath: String! (scalar)
        if (ec.Includes("folderPath",true))
        {
            if(this.FolderPath == null) {

                this.FolderPath = "FETCH";

            } else {


            }
        }
        else if (this.FolderPath != null && ec.Excludes("folderPath",true))
        {
            this.FolderPath = null;
        }
        //      C# -> System.Int32? HelperFlowCount
        // GraphQL -> helperFlowCount: Int! (scalar)
        if (ec.Includes("helperFlowCount",true))
        {
            if(this.HelperFlowCount == null) {

                this.HelperFlowCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.HelperFlowCount != null && ec.Excludes("helperFlowCount",true))
        {
            this.HelperFlowCount = null;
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
    }


    #endregion

    } // class OktaWorkflow
    
    #endregion

    public static class ListOktaWorkflowExtensions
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
            this List<OktaWorkflow> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaWorkflow> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaWorkflow> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaWorkflow());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaWorkflow> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types