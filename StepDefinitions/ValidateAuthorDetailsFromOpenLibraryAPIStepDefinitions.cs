using APIAutomationDCS.Data;
using APIAutomationDCS.Models;
using FluentAssertions;
using Newtonsoft.Json;
using RestSharp;
using TechTalk.SpecFlow;

namespace APIAutomationDCS.StepDefinitions
{
    [Binding]
    public class ValidateAuthorDetailsFromOpenLibraryAPIStepDefinitions
    {
        private RestClient restClient;
        private RestResponse restResponse;

        [Given("I have the OpenLibrary Author API endpoint")]
        public void GivenIHaveTheOpenLibraryAuthorAPIEndpoint()
        {
            restClient = new RestClient(TestData.BaseUrl);
        }

        [When("I send a GET request")]
        public void WhenISendAGETRequest()
        {
            var request = new RestRequest(TestData.resource, Method.Get);
            restResponse = restClient.Execute(request);
            restResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK, "the API should return 200 OK");
            var content = restResponse.Content;
            content.Should().NotBeNullOrWhiteSpace("the response content should not be empty");
        }


        [Then("the response should contain {string} and {string}")]
        public void ThenTheResponseShouldContainAnd(string personalName, string alternateName)
        {
            Author author = JsonConvert.DeserializeObject<Author>(restResponse.Content);

            author.Should().NotBeNull("the author object should not be null");
            personalName.Should().Be(author.PersonalName, "personal name matches with expected value");
            author.AlternateNames.Should().NotBeNullOrEmpty("alternate names should not be null or empty");
            alternateName.Should().BeOneOf(author.AlternateNames, "alternate names should contain the expected value");
        }
    }
}
