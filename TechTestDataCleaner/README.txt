				Readme TechTestDataCleaner

Was made on .NET 8.0 (Long term support) on Visual Studio 2022 on Windows 10
Based on information given and through testing I set Active & ID to JsonElements when
the variables are initialised before cleaning as they're outputs were inconsistent in data type.
I used swagger to test my code throughtout development, 
to use swagger build the project and press F5


					SOLUTION GUIDE

Program.cs
This is the main program of the project
It sets up all the services and has the endpoints
Also sets up Swagger for testing purposes 


					SERVICES FOLDER

ApiService.cs
This class handles external API calls only
It uses the key provided with a API response returning as RawLearner List
During creation returned JSON as a string for testing purposes to test API call

CleaningService.cs
This class handles the cleaning of data using a for loop while accounting for nulls
It trims and returns the raw values and returns empty strings if null
Certain fields that have messy outputs are converted to JsonElements
to be handled correctly here by converting them to correct types if possible
Cleaning service also deals with invalids by adding them to Invalid list through failing 
validation or trimming, and not being correct values


					MODELS FOLDER

ApiResponse.cs
This model sets the API's response into a RawLearner List based on the variables set out
in that model

CleanLearner.cs
This model is the expected outcome of the data being provided, when the data is cleaned
it should fit these variable assignments otherwise it will be invalid, in the case
values are invalid they're turned null or empty

RawLearner.cs
This model establishes the raw data into flexible variables to be ready to be cleaned
to later be set their correct types or put into invalid

InvalidLearner.cs
This model uses a RawLearner object and Establishes a new Variable, Reason which will be given
with the invalid raw data from the RawLearner to provide a reason why the Data was deemed invalid

					CONCLUSION
Upon completion of the Project if i had another go at this project I would set flexible
Variable types to all the Variables in RawLearner to ensure all the data can be error free incase of output mistakes
I'd also would of liked to Output the data into a cleaner format in a .txt file database ready.
I would also like to see if I could trim any parts of my code to make it more efficient and cleaner.
I also would like if I had time to make the Invalid section provide a count or be more efficient.