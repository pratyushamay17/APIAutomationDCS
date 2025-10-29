using RestSharp;
using FluentAssertions;
using TechTalk.SpecFlow;
using Newtonsoft.Json.Linq;
using APIAutomationDCS.Data;
using APIAutomationDCS.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;


namespace APIAutomationDCS.StepDefinitions
{
    [Binding]
    public class OpenLibrarySteps
    {
        private RestClient restClient;
        private RestResponse restResponse;
        private JObject jsonResponse;



        //[Given(@"I have the OpenLibrary Author API endpoint")]
        //public void GivenIHaveTheOpenLibraryAuthorAPIEndpoint()
        //{
        //    restClient = new RestClient(TestData.BaseUrl);
        //}

        //[When(@"I send a GET request")]
        //public async Task WhenISendAGETRequest()
        //{
        //    var request = new RestRequest(TestData.resource, Method.Get);
        //    restResponse = await restClient.ExecuteAsync(request);
        //    restResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "the API should return 200 OK");
        //    var content = restResponse.Content;
        //    content.Should().NotBeNullOrWhiteSpace("the response content should not be empty");
        //    //Assert.IsFalse(string.IsNullOrWhiteSpace(content), "Response content was empty.");
        //}

        ////[Then(@"the response should contain ""(.*)"" as ""(.*)""")]
        ////public void ThenTheResponseShouldContainPersonalName(string personalName, string alternateName)
        ////{
        ////    Author author = JsonConvert.DeserializeObject<Author>(restResponse.Content);

        ////    personalName.Should().Be(author.PersonalName, "personal name matches with expected value");
        ////    alternateName.Should().BeOneOf(author.AlternateNames, "alternate names should contain the expected value");

        ////    //Assert.AreEqual(personalName, author.PersonalName, "personal name matches with expected value");
        ////    //Assert.IsTrue(author.AlternateNames.Contains(alternateName));

        ////}

        //[Then("the response should contain {string} and {string}")]
        //public void ThenTheResponseShouldContainAnd(string personalName, string alternateName)
        //{
        //    Author author = JsonConvert.DeserializeObject<Author>(restResponse.Content);

        //    personalName.Should().Be(author.PersonalName, "personal name matches with expected value");
        //    alternateName.Should().BeOneOf(author.AlternateNames, "alternate names should contain the expected value");
        //}


    }
}
