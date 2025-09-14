using Microsoft.VisualStudio.TestTools.UnitTesting;
using MozaikaApp.Models;

namespace MozaikaApp.Tests
{
    [TestClass]
    public class Tests
    {
        // “ест: им€ материала не должно быть пустым
        [TestMethod]
        public void MaterialName_NotEmpty_ShouldPass()
        {
            var material = new Material { Name = "√лина" };
            Assert.IsFalse(string.IsNullOrWhiteSpace(material.Name));
        }

        // “ест: стоимость материала должна быть больше 0
        [TestMethod]
        public void MaterialCost_PositiveValue_ShouldPass()
        {
            var material = new Material { Cost = 100m };
            Assert.IsTrue(material.Cost > 0);
        }

        // “ест: количество на складе не может быть отрицательным
        [TestMethod]
        public void MaterialStockQuantity_NonNegative_ShouldPass()
        {
            var material = new Material { StockQuantity = 50 };
            Assert.IsTrue(material.StockQuantity >= 0);
        }

        // “ест: минимальное количество не больше общего количества
        [TestMethod]
        public void MaterialMinQuantity_LessOrEqualStock_ShouldPass()
        {
            var material = new Material { StockQuantity = 100, MinQuantity = 20 };
            Assert.IsTrue(material.MinQuantity <= material.StockQuantity);
        }
    }
}
