## Instructions:
Create a class library project named eRecipe.Scraper. The purpose of this library will be to scrape a web url and pull out a recipe, if one exists. this will then be assigned to a recipe class that will consist of all the appropriate details, including images, etc. 

## notes: 
- create functionality to pre-scan the url to see if a recipe exists, or perhaps just return null if one does not.
- once complete, add a service to the Batch worker project that can unitize this class library by taking a url as a command line input argument