export interface Student {
  id: number;
  name: string;
  rollNo: string;
  department: string;
  image: string;
}

export const students: Student[] = [
  {
    id: 101,
    name: 'Ravi Kumar',
    rollNo: 'CS101',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=12'
  },
  {
    id: 102,
    name: 'Priya',
    rollNo: 'EC102',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=47'
  },
  {
    id: 103,
    name: 'Arjun',
    rollNo: 'IT103',
    department: 'IT',
    image: 'https://i.pravatar.cc/150?img=13'
  },
  {
    id: 104,
    name: 'Sneha',
    rollNo: 'CS104',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=44'
  },
  {
    id: 105,
    name: 'Rahul',
    rollNo: 'ME105',
    department: 'MECH',
    image: 'https://i.pravatar.cc/150?img=14'
  },
  {
    id: 106,
    name: 'Anjali',
    rollNo: 'EC106',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=45'
  }
];