using Rise.Client.Pages.Contact;
using Rise.Client.Pages.Contact.Components;
using Shouldly;
using System.Collections.Generic;
using System.Linq;

namespace Rise.Client.Pages
{
    public class ContactPageTests : TestContext
    {
        [Fact]
        public void ContactPageRendersCorrectly()
        {
            // Arrange
            var cut = RenderComponent<ContactPage>();

            // Act
            var buttons = cut.FindComponents<ButtonContact>();

            // Assert
            buttons.Count.ShouldBe(4, "Expected exactly 4 buttons to be rendered.");

            var buttonTexts = new List<string>
            {
                "Lumière Mechelen",
                "Lumière Brugge",
                "Lumière Antwerpen",
                "Cinema Cartoon's"
            };

            foreach (var expectedText in buttonTexts)
            {
                buttons.ShouldContain(b => b.Find("button").TextContent.Contains(expectedText),
                    $"Expected to find a button with text '{expectedText}'.");
            }
        }

   
        [Fact]
        public void ClickingMechelenButtonDisplaysInfoMechelen()
        {
            // Arrange
            var cut = RenderComponent<ContactPage>();

            //act
            var buttons = cut.FindComponents<ButtonContact>();
            var mechelenButton = buttons.Single(b => b.Find("button").TextContent.Contains("Lumière Mechelen")); // Zoek de juiste knop
            mechelenButton.Find("button").Click();  // Klik op de Mechelen-knop

            // Assert
            cut.Find("#infoMechelen").ShouldNotBeNull("Expected the InfoMechelen component to be displayed when Mechelen button is clicked.");
        }

        [Fact]
        public void ClickingAntwerpenButtonDisplaysInfoAntwerpen()
        {
            // Arrange
            var cut = RenderComponent<ContactPage>();

            //act
            var buttons = cut.FindComponents<ButtonContact>();
            var antwerpenButton = buttons.Single(b => b.Find("button").TextContent.Contains("Lumière Antwerpen")); // Zoek de juiste knop
            antwerpenButton.Find("button").Click();  // Klik op de Antwerpen-knop

            // Assert
            cut.Find("#infoAntwerpen").ShouldNotBeNull("Expected the InfoAntwerpen component to be displayed when Antwerpen button is clicked.");
        }

        [Fact]
        public void ClickingBruggeButtonDisplaysInfoBrugge()
        {
            // Arrange
            var cut = RenderComponent<ContactPage>();

            //act
            var buttons = cut.FindComponents<ButtonContact>();
            var bruggeButton = buttons.Single(b => b.Find("button").TextContent.Contains("Lumière Brugge")); // Zoek de juiste knop
            bruggeButton.Find("button").Click();  // Klik op de Brugge-knop

            // Assert
            cut.Find("#infoBrugge").ShouldNotBeNull("Expected the InfoBrugge component to be displayed when Brugge button is clicked.");
        }

        [Fact]
        public void ClickingCartoonButtonDisplaysInfoCartoon()
        {
            // Arrange
            var cut = RenderComponent<ContactPage>();

            //act
            var buttons = cut.FindComponents<ButtonContact>();
            var cartoonButton = buttons.Single(b => b.Find("button").TextContent.Contains("Cinema Cartoon's")); // Zoek de juiste knop
            cartoonButton.Find("button").Click();  // Klik op de Cartoon-knop

            // Assert
            cut.Find("#infoCartoon").ShouldNotBeNull("Expected the InfoCartoon component to be displayed when Cartoon button is clicked.");
        }

    }
}