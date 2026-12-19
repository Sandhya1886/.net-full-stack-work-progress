
export function LogClass(target: Function): void {
    console.log(`Class Decorator Applied: ${target.name}`);
}
