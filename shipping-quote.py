# The first line of the program must be a specific welcome message
print("Welcome to Package Express. Please follow the instructions below.")

# Prompt the user for the package weight and convert the input to a float
weight = float(input("Please enter the package weight:\n"))

# Requirement: If weight is greater than 50, display error and terminate
if weight > 50:
    print("Package too heavy to be shipped via Package Express. Have a good day.")
    # In a script, the program ends naturally here if we use an if/else or sys.exit()
else:
    # Prompt user for the three dimensions (width, height, length)
    width = float(input("Please enter the package width:\n"))
    height = float(input("Please enter the package height:\n"))
    length = float(input("Please enter the package length:\n"))

    # Requirement: If dimensions total (sum) is greater than 50, display error and terminate
    if (width + height + length) > 50:
        print("Package too big to be shipped via Package Express.")
    else:
        # Calculation: (Width * Height * Length * Weight) / 100
        # First, find the volume (product of three dimensions)
        volume = width * height * length
        
        # Multiply volume by weight and divide by 100 to get the quote
        quote = (volume * weight) / 100

        # Display the final quote formatted as a dollar amount with two decimal places
        print(f"Your estimated total for shipping this package is: ${quote:.2f}")
        print("Thank you!")

