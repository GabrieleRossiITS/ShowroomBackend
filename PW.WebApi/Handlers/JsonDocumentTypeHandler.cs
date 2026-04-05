using System;
using System.Data;
using System.Text.Json;
using Dapper;

namespace PW.WebApi.Handlers
{
    public class JsonDocumentTypeHandler : SqlMapper.TypeHandler<JsonDocument?>
    {
        public override void SetValue(IDbDataParameter parameter, JsonDocument? value)
        {
            parameter.Value = value == null ? DBNull.Value : value.RootElement.GetRawText();
            parameter.DbType = DbType.String;
        }

        public override JsonDocument? Parse(object value)
        {
            if (value is string json && !string.IsNullOrWhiteSpace(json))
            {
                return JsonDocument.Parse(json);
            }

            return null;
        }
    }
}