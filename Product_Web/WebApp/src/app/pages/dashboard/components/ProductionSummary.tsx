import { Card, CardHeader, CardContent, Grid2 as Grid, useTheme, Typography } from "@mui/material";
import { AccessTime, Error, CheckCircle, BarChart, SvgIconComponent } from "@mui/icons-material";
import { styled } from "@mui/material/styles";
import { useTranslation } from "react-i18next";
import React from "react";

const StyledCard = styled(Card)(({ theme }) => ({
    textAlign: "center",
    boxShadow: "0 0.5rem 0.5rem rgba(0,0,0,.15) !important",
    "& .MuiCardHeader-title": {
        fontSize: "1.2rem",
        fontWeight: "bold",
    },
    "& .MuiCardContent-root": {
        fontSize: "1.5rem",
        color: theme.palette.text.secondary,
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        gap: "10px",

    },
}));

const SummaryCard = ({ value, color, textColor, title, icon, borderBottomColor }: { borderBottomColor: string, icon: SvgIconComponent, title: string, textColor: string, value: number | string, color: string }) => {
    return (
        <StyledCard variant="outlined" sx={{ borderBottom: `5px solid ${borderBottomColor}` }} >
            <CardHeader sx={{ color: textColor }} title={title} />
            <CardContent sx={{ py: 0 }}>
                {React.createElement(icon, { fontSize: "large", color: color as "inherit" | "action" | "disabled" | "primary" | "secondary" | "error" | "info" | "success" | "warning" })}
                <Typography variant="h4">
                    {value}
                </Typography>
            </CardContent>
        </StyledCard>
    )
};

interface ProductionData {
    productionOutput: number;
    planCompletionRate: number;
    defectRate: number;
    machineDowntime: string;
}

const ProductionSummary = ({ data }: { data: ProductionData }) => {
    const { t } = useTranslation();
    const theme = useTheme();
    const summaryItems = [
        { key: "totalOutput", borderBottomColor: theme.palette.info.main, value: data.productionOutput, icon: BarChart, color: "info", title: t("dashBoard.total_output") },
        { key: "completionRate", borderBottomColor: theme.palette.success.light, value: data.planCompletionRate, icon: CheckCircle, color: "success", title: t("dashBoard.completion_rate") },
        { key: "errorRate", borderBottomColor: theme.palette.error.light, value: data.defectRate, icon: Error, color: "error", title: t("dashBoard.error_rate") },
        { key: "downtime", borderBottomColor: theme.palette.action.disabled, value: data.machineDowntime, icon: AccessTime, color: "action", title: t("dashBoard.downtime") },
    ];

    return (
        <Grid container spacing={2}>
            {summaryItems.map(({ key, value, icon, color, title, borderBottomColor }) => (
                <Grid key={key} size={3}>
                    <SummaryCard
                        value={value}
                        icon={icon}
                        color={color}
                        borderBottomColor={borderBottomColor}
                        textColor={`${color}.main`}
                        title={title}
                    />
                </Grid>
            ))}
        </Grid>
    );
};

export default ProductionSummary;
