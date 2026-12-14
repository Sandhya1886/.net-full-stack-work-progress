
class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    showName(): void {
        console.log("Name:", this.name);
    }
}

interface Sports {
    playSports(): void;
}

interface Studies {
    study(): void;
}

class Student extends Person implements Sports {
    playSports(): void {
        console.log(this.name + " is playing sports");
    }
}

class CollegeStudent extends Person implements Studies {
    study(): void {
        console.log(this.name + " is studying");
    }
}

class AllRounder extends Student implements Studies {
    study(): void {
        console.log(this.name + " is studying");
    }
}

const student = new Student("Ravi");
const collegeStudent = new CollegeStudent("Priya");
const allRounder = new AllRounder("Arun");

student.showName();
student.playSports();

collegeStudent.showName();
collegeStudent.study();

allRounder.showName();
allRounder.playSports();
allRounder.study();