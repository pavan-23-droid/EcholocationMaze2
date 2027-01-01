# Global dictionary to store user accounts mapped by their unique USN

accounts = {}

def get_amount(prompt, allow_zero=False):
    """Validates and returns a non-negative floating-point monetary amount."""
    while True:
        try:
            amount = float(input(prompt))
            if amount > 0 or (allow_zero and amount == 0):
                return amount
            print("Enter an amount greater than zero.")
        except ValueError:
            print("Please enter a valid number.")

def create_account():
    """Registers a new savings account with USN, name, 4-digit PIN, and initial balance."""
    print("\n--- Create BMSCE Savings Account ---")

    # Validate unique, non-empty USN
    while True:
        usn = input("Enter your USN: ").strip().upper()
        if not usn:
            print("USN cannot be empty.")
        elif usn in accounts:
            print("An account with this USN already exists.")
        else:
            break

    # Validate non-empty account holder name
    name = input("Enter your name: ").strip()
    while not name:
        name = input("Name cannot be empty. Enter your name: ").strip()

    # Validate strictly 4-digit numeric PIN
    pin = input("Create a 4-digit PIN: ")
    while len(pin) != 4 or not pin.isdigit():
        pin = input("PIN must be exactly 4 digits. Try again: ")

    balance = get_amount("Enter your starting balance: ₹", allow_zero=True)

    # Store account details in the global dictionary
    accounts[usn] = {
        "name": name,
        "account_type": "Savings",
        "pin": pin,
        "balance": balance,
        "transactions": [],
    }

    print(f"\nBMSCE Savings account created for {name}.")
    print(f"USN: {usn}")

def login():
    """Authenticates a user using USN and PIN with a maximum of 3 attempts."""
    if not accounts:
        print("There are no accounts yet. Create an account first.")
        return

    attempts = 3
    while attempts > 0:
        usn = input("Enter your USN: ").strip().upper()
        pin = input("Enter your PIN: ")

        if usn in accounts and accounts[usn]["pin"] == pin:
            print(f"\nWelcome, {accounts[usn]['name']}!")
            atm_menu(usn)
            return

        attempts -= 1
        print(f"Incorrect USN or PIN. Attempts left: {attempts}")

    print("Too many incorrect attempts. Login ended.")

def atm_menu(usn):
    """Displays the interactive ATM menu for an authenticated user."""
    account = accounts[usn]

    while True:
        print("\n--- BMSCE Savings ATM ---")
        print(f"Account holder: {account['name']}")
        print("1. Check balance")
        print("2. Deposit")
        print("3. Withdraw")
        print("4. Mini statement")
        print("5. Log out")
        print("6. Delete current account")

        choice = input("Choose an option: ")

        if choice == "1":
            print(f"Your balance is ₹{account['balance']:.2f}")

        elif choice == "2":
            amount = get_amount("Deposit amount: ₹")
            account["balance"] += amount
            account["transactions"].append(
                ("Deposit", amount, account["balance"])
            )
            print(f"Deposit complete. Balance: ₹{account['balance']:.2f}")

        elif choice == "3":
            amount = get_amount("Withdrawal amount: ₹")
            if amount > account["balance"]:
                print("Insufficient funds.")
            else:
                account["balance"] -= amount
                account["transactions"].append(
                    ("Withdrawal", amount, account["balance"])
                )
                print(f"Withdrawal complete. Balance: ₹{account['balance']:.2f}")

        elif choice == "4":
            print("\n--- Mini Statement ---")
            if not account["transactions"]:
                print("No transactions yet.")
            else:
                # Display the last 5 transactions
                for number, (kind, amount, balance) in enumerate(
                    account["transactions"][-5:], start=1
                ):
                    print(
                        f"{number}. {kind}: ₹{amount:.2f} "
                        f"| Balance: {balance:.2f}"
                    )
            print(f"Current balance: ₹{account['balance']:.2f}")

        elif choice == "5":
            print("Logged out.")
            break

        elif choice == "6":
            confirm = input(
                "Delete this account permanently from the dictionary? (y/n): "
            ).strip().lower()

            if confirm == "y":
                del accounts[usn]
                print("Account deleted.")
                break
            else:
                print("Account was not deleted.")

        else:
            print("Choose an option from 1 to 6.")

def print_accounts():
    """Displays all registered accounts while masking sensitive PIN information."""
    if not accounts:
        print("No accounts have been created yet.")
        return

    print("\n--- Accounts Dictionary ---")
    for usn, account in accounts.items():
        # Exclude the PIN from the displayed account details
        details = {key: value for key, value in account.items() if key != "pin"}
        print(f"{usn}: {details}")

def run_atm():
    """Main entry point running the primary ATM menu loop."""
    while True:
        print("\n=== BMSCE ATM ===")
        print("1. Create savings account")
        print("2. Login")
        print("3. Print accounts dictionary")
        print("4. Exit")

        choice = input("Choose an option: ")

        if choice == "1":
            create_account()
        elif choice == "2":
            login()
        elif choice == "3":
            print_accounts()
        elif choice == "4":
            print("Thank you for using BMSCE ATM.")
            break
        else:
            print("Choose an option from 1 to 4.")

# Start the ATM application
run_atm()
