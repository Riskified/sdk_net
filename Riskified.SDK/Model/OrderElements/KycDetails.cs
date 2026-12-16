using System;
using System.Runtime.Serialization;
using Riskified.SDK.Utils;
using Newtonsoft.Json;

namespace Riskified.SDK.Model.OrderElements
{
    public class KycDetails: IJsonSerializable
    {

        public void Validate(Validations validationType = Validations.Weak)
        {
        }

        [JsonProperty(PropertyName = "vendor_name")]
        public string VendorName { get; set; }

        /// <summary>
        /// When the KYC check was attempted by the vendor, sent as <c>updated_at</c>. This is the correct name;
        /// while existing integrations move over (DEV-149310), the same value is also sent as the legacy
        /// <c>update_at</c>.
        /// </summary>
        [JsonProperty(PropertyName = "updated_at")]
        public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>
        /// The legacy, misspelled name of <see cref="UpdatedAt"/>. Both properties share one value, so setting
        /// either one sets both.
        /// </summary>
        [JsonIgnore]
        [Obsolete("Use UpdatedAt (updated_at), the correct name (same value); UpdateAt and the update_at key are removed in a future major version (DEV-149310 phase 2).")]
        public DateTimeOffset? UpdateAt
        {
            get { return UpdatedAt; }
            set { UpdatedAt = value; }
        }

        // update_at is the legacy misspelling of updated_at. Until phase 2 of DEV-149310 removes it, it's
        // still sent with the same value and still read back into UpdatedAt. Not sent with the
        // compatibility switch on (5.6.x didn't send it).
        [JsonProperty(PropertyName = "update_at")]
        private DateTimeOffset? UpdateAtWire
        {
            get { return _legacyWireFormat ? null : UpdatedAt; }
            set
            {
                if (value != null)
                {
                    UpdatedAt = value;
                }
            }
        }

        private bool _legacyWireFormat;

        [OnSerializing]
        private void OnSerializingKycDetails(StreamingContext context)
        {
            _legacyWireFormat = WireOptions.IsLegacy(context);
        }

        [JsonProperty(PropertyName = "kyc_verified")]
        public bool KycVerified { get; set; }

        [JsonProperty(PropertyName = "kyc_type")]
        public string KycType { get; set; }
    }
}
