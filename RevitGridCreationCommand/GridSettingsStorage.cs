using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Persists the last-applied GridInputData on the document itself (via Extensible
    /// Storage on ProjectInformation), so reopening the dialog restores the exact values
    /// typed last time - including Origin and Line extensions, which have no corresponding
    /// property on a Grid/Level to read back from model geometry.
    /// </summary>
    public static class GridSettingsStorage
    {
        private static readonly Guid SchemaGuid = new("5B8E6F2A-5D3B-4B8E-9C9C-7F1A2B3C4D5E");

        private static Schema GetOrCreateSchema()
        {
            var schema = Schema.Lookup(SchemaGuid);
            if (schema != null) return schema;

            var builder = new SchemaBuilder(SchemaGuid);
            builder.SetSchemaName("GridManagerLastInput");
            builder.SetVendorId("GRDMGR");
            builder.SetReadAccessLevel(AccessLevel.Public);
            builder.SetWriteAccessLevel(AccessLevel.Public);

            builder.AddSimpleField("XCoordinates", typeof(string));
            builder.AddSimpleField("XLabels", typeof(string));
            builder.AddSimpleField("XExtendBelow", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("XExtendAbove", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("YCoordinates", typeof(string));
            builder.AddSimpleField("YLabels", typeof(string));
            builder.AddSimpleField("YExtendLeft", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("YExtendRight", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("ZCoordinates", typeof(string));
            builder.AddSimpleField("OriginX", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("OriginY", typeof(double)).SetSpec(SpecTypeId.Number);
            builder.AddSimpleField("OriginZ", typeof(double)).SetSpec(SpecTypeId.Number);

            return builder.Finish();
        }

        /// <summary>Must be called from within an open transaction.</summary>
        public static void Save(Document doc, GridInputData input)
        {
            var schema = GetOrCreateSchema();
            var entity = new Entity(schema);

            entity.Set(schema.GetField("XCoordinates"), input.XCoordinates ?? "");
            entity.Set(schema.GetField("XLabels"), input.XLabels ?? "");
            entity.Set(schema.GetField("XExtendBelow"), input.XExtendBelow, UnitTypeId.General);
            entity.Set(schema.GetField("XExtendAbove"), input.XExtendAbove, UnitTypeId.General);
            entity.Set(schema.GetField("YCoordinates"), input.YCoordinates ?? "");
            entity.Set(schema.GetField("YLabels"), input.YLabels ?? "");
            entity.Set(schema.GetField("YExtendLeft"), input.YExtendLeft, UnitTypeId.General);
            entity.Set(schema.GetField("YExtendRight"), input.YExtendRight, UnitTypeId.General);
            entity.Set(schema.GetField("ZCoordinates"), input.ZCoordinates ?? "");
            entity.Set(schema.GetField("OriginX"), input.OriginX, UnitTypeId.General);
            entity.Set(schema.GetField("OriginY"), input.OriginY, UnitTypeId.General);
            entity.Set(schema.GetField("OriginZ"), input.OriginZ, UnitTypeId.General);

            doc.ProjectInformation.SetEntity(entity);
        }

        public static GridInputData? Load(Document doc)
        {
            var schema = Schema.Lookup(SchemaGuid);
            if (schema == null) return null;

            var entity = doc.ProjectInformation.GetEntity(schema);
            if (!entity.IsValid()) return null;

            return new GridInputData
            {
                XCoordinates = entity.Get<string>(schema.GetField("XCoordinates")),
                XLabels = entity.Get<string>(schema.GetField("XLabels")),
                XExtendBelow = entity.Get<double>(schema.GetField("XExtendBelow"), UnitTypeId.General),
                XExtendAbove = entity.Get<double>(schema.GetField("XExtendAbove"), UnitTypeId.General),
                YCoordinates = entity.Get<string>(schema.GetField("YCoordinates")),
                YLabels = entity.Get<string>(schema.GetField("YLabels")),
                YExtendLeft = entity.Get<double>(schema.GetField("YExtendLeft"), UnitTypeId.General),
                YExtendRight = entity.Get<double>(schema.GetField("YExtendRight"), UnitTypeId.General),
                ZCoordinates = entity.Get<string>(schema.GetField("ZCoordinates")),
                OriginX = entity.Get<double>(schema.GetField("OriginX"), UnitTypeId.General),
                OriginY = entity.Get<double>(schema.GetField("OriginY"), UnitTypeId.General),
                OriginZ = entity.Get<double>(schema.GetField("OriginZ"), UnitTypeId.General),
            };
        }
    }
}
