Required .NET10

Step 1: Clone the Project it is currently public only

Step 2: Once you clone then build and after that it will start running on this 'https://localhost:7086'. 

Step 3: If not then please check on which port application is currently running then you need to trigger get url with `https://localhost:7086/convert?sourceCurrency=USD&targetCurrency=INR&amount=100`;

Below is the expected response

{
  "exchangeRate": 74,
  "convertedAmount": 7400
}
