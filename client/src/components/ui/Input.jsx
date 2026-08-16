export default function Input({ lable, type = "text", value, onChange, error, ...props}){
    return (
        <div className="mb-5">
            <lable className="block text-sm font-medium text-slate mb-1.5">
                {lable}
            </lable>
            <input
                type={type}
                value={value}
                onChange={onChange}
                className={`w-full px-4 py-2.5 rounded-md border bg-white text-ink
                    font-body text-[15px] placeholder:text-slate/40
                    focus:outline-none focus:ring-2 focus:ring-honor/50 focus:border-honor
                    transition-colors
                    ${error ? "border-red-400" : "border-line"}`}
                {...props}
            />
            {error && <p className="mt-1 text-xs text-red-500">{error}</p>}
        </div>
    )
}