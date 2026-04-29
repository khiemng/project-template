export declare const ALERT_TYPE: {
    readonly SUCCESS: "success";
    readonly INFO: "info";
    readonly WARNING: "warning";
    readonly ERROR: "danger";
};
export type AlertType = typeof ALERT_TYPE[keyof typeof ALERT_TYPE];
