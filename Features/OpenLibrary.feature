Feature: Validate author details from OpenLibrary API

	As an API tester
	I want to verify author details
	So I can confirm the response data is returned correctly

Scenario: Verify author details
	Given I have the OpenLibrary Author API endpoint
	When I send a GET request
	Then the response should contain "<personalName>" and "<alternateName>"

	Examples: 
	| personalName       | alternateName      |
	| Sachi Rautroy      | Yugashrashta Sachi Routray     |
		