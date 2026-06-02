// Herald.OSS Serilog compat (Layer 1) — one alias swaps the entire Serilog surface.
// Real Serilog removed; call sites unchanged. See migrate/herald-0.12.5.
global using Serilog = MMP.Herald.Serilog;
// SNAG (undocumented): ReadFrom.Configuration(...) lives in Herald.OSS.Serilog.Settings,
// NOT in MMP.Herald.Serilog — so the single Serilog alias above does not surface it.
// Real Serilog ships this extension in the `Serilog` namespace; Herald split it out.
// Without this line, LoggingSetup.cs fails CS1061 on `ReadFrom.Configuration`.
global using Herald.OSS.Serilog.Settings;
