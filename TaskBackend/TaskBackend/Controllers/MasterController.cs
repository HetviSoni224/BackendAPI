using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json;
namespace TaskBackend.Controllers
{
    

    [ApiController]
    [Route("api/[controller]")]
    public class MasterController : ControllerBase
    {
        private readonly string _filePath;

        public MasterController()
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "data.json");
        }

        [HttpGet]
        public IActionResult Get()
        {
            var json = System.IO.File.ReadAllText(_filePath);
            var data = JsonConvert.DeserializeObject<Observation>(json);
            return Ok(data);
        }

        [HttpPost("{id}")]
        public IActionResult Save(int id, [FromBody] Observation data)
        {
            // Fix JsonElement issues by normalizing all Value fields
            foreach (var dataItem in data.Datas)
            {
                foreach (var prop in dataItem.Properties)
                {
                    if (prop.Value is JsonElement element)
                    {
                        prop.Value = ExtractValueFromJsonElement(element);
                    }
                }
            }

            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            System.IO.File.WriteAllText(_filePath, json);
            return Ok(new { message = $"Saved successfully for ID: {id}" });
        }

        // Helper: Converts JsonElement to actual object
        private object ExtractValueFromJsonElement(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.String:
                    return element.GetString();
                case JsonValueKind.Number:
                    if (element.TryGetInt64(out long l))
                        return l;
                    if (element.TryGetDouble(out double d))
                        return d;
                    return null;
                case JsonValueKind.True:
                case JsonValueKind.False:
                    return element.GetBoolean();
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    return null;
                default:
                    return element.ToString(); // fallback for arrays/objects
            }
        }


        public class Observation
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public List<ObservationData> Datas { get; set; }
        }

        public class ObservationData
        {
            public DateTime SamplingTime { get; set; }
            public List<PropertyItem> Properties { get; set; }
        }

        public class PropertyItem
        {
            public object Value { get; set; }
            public string Label { get; set; }

        }

    }
}
