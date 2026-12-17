using BlueTracker.SDK.Performance.Model.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace BlueTracker.SDK.Performance.DTO.Query
{
    public class VoluntaryEmission
    {
        /// <summary>
        /// The aggregate type for which the voluntary emissions are reported.
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public AggregateOptions Aggregate { get; set; }

        /// <summary>
        /// The fuel kind for which the voluntary emissions are reported.
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public FuelKindOptions FuelKind { get; set; }

        /// <summary>
        /// The NOx voluntary emissions [mt].
        /// </summary>
        public double? Nox { get; set; }

        /// <summary>
        /// The SOx voluntary emissions [mt].
        /// </summary>
        public double? Sox { get; set; }

        /// <summary>
        /// The PM10 voluntary emissions [mt].
        /// </summary>
        public double? ParticulateMatter10 { get; set; }

        /// <summary>
        /// The PM2.5 voluntary emissions [mt].
        /// </summary>
        public double? ParticulateMatter2Point5 { get; set; }

        /// <summary>
        /// The Black Carbon voluntary emissions [mt].
        /// </summary>
        public double? BlackCarbon { get; set; }

        /// <summary>
        /// The NMVOC voluntary emissions [mt].
        /// </summary>
        public double? NmVoc { get; set; }
    }
}
