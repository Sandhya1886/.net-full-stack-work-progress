
class Bank {
    calculateInterest(): void {
        console.log("Bank interest rate is 5%");
    }
}

class SBI extends Bank {
    override calculateInterest(): void {
        console.log("SBI interest rate is 7%");
    }
}

class HDFC extends Bank {
    override calculateInterest(): void {
        console.log("HDFC interest rate is 8%");
    }
}

const banks: Bank[] = [
    new Bank(),
    new SBI(),
    new HDFC()
];

for (const bank of banks) {
    bank.calculateInterest();
}