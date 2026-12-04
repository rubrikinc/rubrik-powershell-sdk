// ActiveDirectoryComparisonSnapshotInfo.cs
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
    #region ActiveDirectoryComparisonSnapshotInfo
    public class ActiveDirectoryComparisonSnapshotInfo: BaseType
    {
        #region members

        //      C# -> AsyncRequestStatus? DownloadStatus
        // GraphQL -> downloadStatus: AsyncRequestStatus (type)
        [JsonProperty("downloadStatus")]
        public AsyncRequestStatus? DownloadStatus { get; set; }

        //      C# -> AsyncRequestStatus? OnDemandStatus
        // GraphQL -> onDemandStatus: AsyncRequestStatus (type)
        [JsonProperty("onDemandStatus")]
        public AsyncRequestStatus? OnDemandStatus { get; set; }

        //      C# -> ActiveDirectorySnapshotInfo? Snapshot
        // GraphQL -> snapshot: ActiveDirectorySnapshotInfo (type)
        [JsonProperty("snapshot")]
        public ActiveDirectorySnapshotInfo? Snapshot { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryComparisonSnapshotInfo";
    }

    public ActiveDirectoryComparisonSnapshotInfo Set(
        AsyncRequestStatus? DownloadStatus = null,
        AsyncRequestStatus? OnDemandStatus = null,
        ActiveDirectorySnapshotInfo? Snapshot = null
    ) 
    {
        if ( DownloadStatus != null ) {
            this.DownloadStatus = DownloadStatus;
        }
        if ( OnDemandStatus != null ) {
            this.OnDemandStatus = OnDemandStatus;
        }
        if ( Snapshot != null ) {
            this.Snapshot = Snapshot;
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
        //      C# -> AsyncRequestStatus? DownloadStatus
        // GraphQL -> downloadStatus: AsyncRequestStatus (type)
        if (this.DownloadStatus != null) {
            var fspec = this.DownloadStatus.AsFieldSpec(conf.Child("downloadStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "downloadStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AsyncRequestStatus? OnDemandStatus
        // GraphQL -> onDemandStatus: AsyncRequestStatus (type)
        if (this.OnDemandStatus != null) {
            var fspec = this.OnDemandStatus.AsFieldSpec(conf.Child("onDemandStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "onDemandStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectorySnapshotInfo? Snapshot
        // GraphQL -> snapshot: ActiveDirectorySnapshotInfo (type)
        if (this.Snapshot != null) {
            var fspec = this.Snapshot.AsFieldSpec(conf.Child("snapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "snapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AsyncRequestStatus? DownloadStatus
        // GraphQL -> downloadStatus: AsyncRequestStatus (type)
        if (ec.Includes("downloadStatus",false))
        {
            if(this.DownloadStatus == null) {

                this.DownloadStatus = new AsyncRequestStatus();
                this.DownloadStatus.ApplyExploratoryFieldSpec(ec.NewChild("downloadStatus"));

            } else {

                this.DownloadStatus.ApplyExploratoryFieldSpec(ec.NewChild("downloadStatus"));

            }
        }
        else if (this.DownloadStatus != null && ec.Excludes("downloadStatus",false))
        {
            this.DownloadStatus = null;
        }
        //      C# -> AsyncRequestStatus? OnDemandStatus
        // GraphQL -> onDemandStatus: AsyncRequestStatus (type)
        if (ec.Includes("onDemandStatus",false))
        {
            if(this.OnDemandStatus == null) {

                this.OnDemandStatus = new AsyncRequestStatus();
                this.OnDemandStatus.ApplyExploratoryFieldSpec(ec.NewChild("onDemandStatus"));

            } else {

                this.OnDemandStatus.ApplyExploratoryFieldSpec(ec.NewChild("onDemandStatus"));

            }
        }
        else if (this.OnDemandStatus != null && ec.Excludes("onDemandStatus",false))
        {
            this.OnDemandStatus = null;
        }
        //      C# -> ActiveDirectorySnapshotInfo? Snapshot
        // GraphQL -> snapshot: ActiveDirectorySnapshotInfo (type)
        if (ec.Includes("snapshot",false))
        {
            if(this.Snapshot == null) {

                this.Snapshot = new ActiveDirectorySnapshotInfo();
                this.Snapshot.ApplyExploratoryFieldSpec(ec.NewChild("snapshot"));

            } else {

                this.Snapshot.ApplyExploratoryFieldSpec(ec.NewChild("snapshot"));

            }
        }
        else if (this.Snapshot != null && ec.Excludes("snapshot",false))
        {
            this.Snapshot = null;
        }
    }


    #endregion

    } // class ActiveDirectoryComparisonSnapshotInfo
    
    #endregion

    public static class ListActiveDirectoryComparisonSnapshotInfoExtensions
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
            this List<ActiveDirectoryComparisonSnapshotInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryComparisonSnapshotInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryComparisonSnapshotInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryComparisonSnapshotInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryComparisonSnapshotInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types