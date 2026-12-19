
export function Required(target: any, propertyKey: string): void {

    const privateKey = `_${propertyKey}`;

    Object.defineProperty(target, propertyKey, {
        get: function () {
            return this[privateKey];
        },

        set: function (value: any) {

            if (
                value === undefined ||
                value === null ||
                value.toString().trim() === ""
            ) {
                console.log(`${propertyKey} is required!`);
                this[privateKey] = "";
            } else {
                this[privateKey] = value;
                console.log(`${propertyKey} validation successful.`);
            }
        },

        enumerable: true,
        configurable: true
    });
}