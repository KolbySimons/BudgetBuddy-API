using System;

namespace budgetbuddy.API.Models.Entities
{
    public abstract class BaseEntity
    {
        public DateTime CreatedAt { get; set; }
    }
}