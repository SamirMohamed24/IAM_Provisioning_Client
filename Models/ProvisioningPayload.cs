namespace IAM.Provisioning.Client.Models
{
    public class ProvisioningPayload
    {
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}