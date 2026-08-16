// src/pages/LoginPage.jsx
import { useState } from "react";
import { Eye, EyeOff } from "lucide-react";
import Input from "../components/ui/Input";

const grades = ["A", "A-", "B+", "B", "B-", "C+"];

export default function LoginPage() {
  const [form, setForm] = useState({ email: "", password: "" });
  const [showPassword, setShowPassword] = useState(false);
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const validate = () => {
    const errs = {};
    if (!form.email) errs.email = "Email is required";
    if (!form.password) errs.password = "Password is required";
    return errs;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const errs = validate();
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;

    setLoading(true);
    try {
      // TODO: replace with real API call to .NET backend, e.g.:
      // const res = await fetch("/api/auth/login", {
      //   method: "POST",
      //   headers: { "Content-Type": "application/json" },
      //   body: JSON.stringify(form),
      // });
      await new Promise((r) => setTimeout(r, 800)); // placeholder delay
      console.log("Login submitted:", form);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex bg-parchment font-body">
      {/* Left panel — branding + ledger motif */}
      <div className="hidden lg:flex lg:w-5/12 bg-ink relative flex-col justify-between px-12 py-10">
        <div>
          <span className="font-display text-2xl text-parchment tracking-tight">
            GradePoint
          </span>
        </div>

        <div>
          <h1 className="font-display text-4xl text-parchment leading-tight mb-4">
            Every point,<br />accounted for.
          </h1>
          <p className="text-parchment/60 text-sm max-w-xs">
            Track your GPA, plan your semester, and see exactly where you stand.
          </p>
        </div>

        {/* Signature: grade ledger ticks */}
        <div className="flex items-center gap-3">
          {grades.map((g, i) => (
            <div key={g} className="flex flex-col items-center gap-1.5">
              <div
                className={`w-px h-6 ${i === 0 ? "bg-honor" : "bg-parchment/20"}`}
              />
              <span
                className={`text-xs font-display ${
                  i === 0 ? "text-honor" : "text-parchment/40"
                }`}
              >
                {g}
              </span>
            </div>
          ))}
        </div>
      </div>

      {/* Right panel — form */}
      <div className="flex-1 flex items-center justify-center px-6 py-12">
        <div className="w-full max-w-sm">
          <div className="mb-8">
            <h2 className="font-display text-3xl text-ink mb-2">Welcome back</h2>
            <p className="text-slate text-sm">Sign in to continue to your dashboard.</p>
          </div>

          <form onSubmit={handleSubmit} noValidate>
            <Input
              label="Email"
              type="email"
              name="email"
              value={form.email}
              onChange={handleChange}
              error={errors.email}
              placeholder="you@school.edu"
            />

            <div className="relative">
              <Input
                label="Password"
                type={showPassword ? "text" : "password"}
                name="password"
                value={form.password}
                onChange={handleChange}
                error={errors.password}
                placeholder="••••••••"
              />
              <button
                type="button"
                onClick={() => setShowPassword((s) => !s)}
                className="absolute right-3 top-[38px] text-slate/50 hover:text-slate"
                tabIndex={-1}
              >
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </div>

            <div className="flex items-center justify-between mb-6 text-sm">
              <label className="flex items-center gap-2 text-slate">
                <input type="checkbox" className="rounded border-line accent-honor" />
                Remember me
              </label>
              <a href="#" className="text-ink font-medium hover:text-honor">
                Forgot password?
              </a>
            </div>

            <button
              type="submit"
              disabled={loading}
              className="w-full bg-ink text-parchment py-2.5 rounded-md font-medium
                hover:bg-ink/90 focus:outline-none focus:ring-2 focus:ring-honor/50
                transition-colors disabled:opacity-60"
            >
              {loading ? "Signing in..." : "Sign in"}
            </button>
          </form>

          <p className="mt-6 text-center text-sm text-slate">
            Don't have an account?{" "}
            <a href="#" className="text-ink font-medium hover:text-honor">
              Create one
            </a>
          </p>
        </div>
      </div>
    </div>
  );
}