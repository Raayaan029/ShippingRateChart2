using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using BaseAppSettings.Utility;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShippingRatePortal.Data.Entities;
using static BaseAppSettings.Utility.Enum;
using System.Linq;

namespace ShippingRatePortal.Data.Entities
{
    public class ConfigurationSetting : DateTimeEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        [Column(TypeName = "nvarchar(MAX)")]
        [MaxLength(int.MaxValue)]
        public string Value { get; set; } = null!;
        public string Description { get; set; } = null!;

        public string? Subject { get; set; }
        public bool? CanBeEdited { get; set; }

        public static void SeedDefault(AppDbContext dbContext)
        {
            List<ConfigurationSetting> configs = new List<ConfigurationSetting>()
            {
                


            };

            try
            {
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}


//// Remove all existing settings
//var existingConfigs = dbContext.ConfigurationSettings.ToList();
//if (existingConfigs.Any())
//{
//    dbContext.ConfigurationSettings.RemoveRange(existingConfigs);
//}

//// Add new settings
//dbContext.ConfigurationSettings.AddRange(configs);

//// Save changes in a single transaction
//dbContext.SaveChanges();