// AgentCloudTool.cs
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
    #region AgentCloudTool
    public class AgentCloudTool: BaseType
    {
        #region members

        //      C# -> AgentCloudAuthorizationStatus? Status
        // GraphQL -> status: AgentCloudAuthorizationStatus! (enum)
        [JsonProperty("status")]
        public AgentCloudAuthorizationStatus? Status { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> DateTime? DiscoveredAt
        // GraphQL -> discoveredAt: DateTime (scalar)
        [JsonProperty("discoveredAt")]
        public DateTime? DiscoveredAt { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> DateTime? LastUsedAt
        // GraphQL -> lastUsedAt: DateTime (scalar)
        [JsonProperty("lastUsedAt")]
        public DateTime? LastUsedAt { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> AgentCloudApplicationRef? Application
        // GraphQL -> application: AgentCloudApplicationRef (type)
        [JsonProperty("application")]
        public AgentCloudApplicationRef? Application { get; set; }

        //      C# -> AgentCloudMcpServerRef? McpServer
        // GraphQL -> mcpServer: AgentCloudMcpServerRef (type)
        [JsonProperty("mcpServer")]
        public AgentCloudMcpServerRef? McpServer { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudTool";
    }

    public AgentCloudTool Set(
        AgentCloudAuthorizationStatus? Status = null,
        System.String? Description = null,
        DateTime? DiscoveredAt = null,
        System.String? Id = null,
        DateTime? LastUsedAt = null,
        System.String? Name = null,
        AgentCloudApplicationRef? Application = null,
        AgentCloudMcpServerRef? McpServer = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( DiscoveredAt != null ) {
            this.DiscoveredAt = DiscoveredAt;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( LastUsedAt != null ) {
            this.LastUsedAt = LastUsedAt;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( Application != null ) {
            this.Application = Application;
        }
        if ( McpServer != null ) {
            this.McpServer = McpServer;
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
        //      C# -> AgentCloudAuthorizationStatus? Status
        // GraphQL -> status: AgentCloudAuthorizationStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
            }
        }
        //      C# -> DateTime? DiscoveredAt
        // GraphQL -> discoveredAt: DateTime (scalar)
        if (this.DiscoveredAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "discoveredAt\n" ;
            } else {
                s += ind + "discoveredAt\n" ;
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
        //      C# -> DateTime? LastUsedAt
        // GraphQL -> lastUsedAt: DateTime (scalar)
        if (this.LastUsedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUsedAt\n" ;
            } else {
                s += ind + "lastUsedAt\n" ;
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
        //      C# -> AgentCloudApplicationRef? Application
        // GraphQL -> application: AgentCloudApplicationRef (type)
        if (this.Application != null) {
            var fspec = this.Application.AsFieldSpec(conf.Child("application"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "application" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudMcpServerRef? McpServer
        // GraphQL -> mcpServer: AgentCloudMcpServerRef (type)
        if (this.McpServer != null) {
            var fspec = this.McpServer.AsFieldSpec(conf.Child("mcpServer"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mcpServer" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AgentCloudAuthorizationStatus? Status
        // GraphQL -> status: AgentCloudAuthorizationStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new AgentCloudAuthorizationStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (ec.Includes("description",true))
        {
            if(this.Description == null) {

                this.Description = "FETCH";

            } else {


            }
        }
        else if (this.Description != null && ec.Excludes("description",true))
        {
            this.Description = null;
        }
        //      C# -> DateTime? DiscoveredAt
        // GraphQL -> discoveredAt: DateTime (scalar)
        if (ec.Includes("discoveredAt",true))
        {
            if(this.DiscoveredAt == null) {

                this.DiscoveredAt = new DateTime();

            } else {


            }
        }
        else if (this.DiscoveredAt != null && ec.Excludes("discoveredAt",true))
        {
            this.DiscoveredAt = null;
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
        //      C# -> DateTime? LastUsedAt
        // GraphQL -> lastUsedAt: DateTime (scalar)
        if (ec.Includes("lastUsedAt",true))
        {
            if(this.LastUsedAt == null) {

                this.LastUsedAt = new DateTime();

            } else {


            }
        }
        else if (this.LastUsedAt != null && ec.Excludes("lastUsedAt",true))
        {
            this.LastUsedAt = null;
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
        //      C# -> AgentCloudApplicationRef? Application
        // GraphQL -> application: AgentCloudApplicationRef (type)
        if (ec.Includes("application",false))
        {
            if(this.Application == null) {

                this.Application = new AgentCloudApplicationRef();
                this.Application.ApplyExploratoryFieldSpec(ec.NewChild("application"));

            } else {

                this.Application.ApplyExploratoryFieldSpec(ec.NewChild("application"));

            }
        }
        else if (this.Application != null && ec.Excludes("application",false))
        {
            this.Application = null;
        }
        //      C# -> AgentCloudMcpServerRef? McpServer
        // GraphQL -> mcpServer: AgentCloudMcpServerRef (type)
        if (ec.Includes("mcpServer",false))
        {
            if(this.McpServer == null) {

                this.McpServer = new AgentCloudMcpServerRef();
                this.McpServer.ApplyExploratoryFieldSpec(ec.NewChild("mcpServer"));

            } else {

                this.McpServer.ApplyExploratoryFieldSpec(ec.NewChild("mcpServer"));

            }
        }
        else if (this.McpServer != null && ec.Excludes("mcpServer",false))
        {
            this.McpServer = null;
        }
    }


    #endregion

    } // class AgentCloudTool
    
    #endregion

    public static class ListAgentCloudToolExtensions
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
            this List<AgentCloudTool> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudTool> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudTool> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudTool());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudTool> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types