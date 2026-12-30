import { useEffect } from "react";
import { useServiceStore } from "../../store/servicesStore";

function Services() {

    const { services, fetchServices } = useServiceStore();
    const serviceItems = services.map(service => 
        <li key={service.serviceId}>{service.name} ---</li>
    );

    useEffect(() => {
        fetchServices();
    }, [fetchServices]);

    return (
        <div>
            <h4>
                {serviceItems}
            </h4>
        </div> 
    );
}

export default Services;