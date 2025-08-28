namespace Entities
{
    public class Country
    {
        /// <summary>
        /// Domain Model for storing country details 
        /// // its like a class but not used to transfer data to and fro
        /// from controller to view and vice versa.
        /// </summary>
        public Guid CountryID{ get; set; }
        public string? CountryName { get; set; }
    }
}
