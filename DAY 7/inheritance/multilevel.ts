
class Grandfather {
    grandfatherName: string;

    constructor(name: string) {
        this.grandfatherName = name;
    }

    showGrandfather(): void {
        console.log("Grandfather:", this.grandfatherName);
    }
}

class Father extends Grandfather {
    fatherName: string;

    constructor(grandfatherName: string, fatherName: string) {
        super(grandfatherName);
        this.fatherName = fatherName;
    }

    showFather(): void {
        console.log("Father:", this.fatherName);
    }
}

class Son extends Father {
    sonName: string;

    constructor(
        grandfatherName: string,
        fatherName: string,
        sonName: string
    ) {
        super(grandfatherName, fatherName);
        this.sonName = sonName;
    }

    showSon(): void {
        console.log("Son:", this.sonName);
    }
}

const son = new Son("Ramesh", "Suresh", "Raj");

son.showGrandfather();
son.showFather();
son.showSon();